using Cade.Enemy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class HookGrabber : MonoBehaviour
    {
        [SerializeField] private float _maxFreq;
        [SerializeField] private float _minFreq;
        [SerializeField] private float _freqRateOfChange;
        [SerializeField] private float _maxObjectMoveSpeed;
        [SerializeField] private float _maximumThrowForce;

        [SerializeField] private LayerMask _validConnectionLayers;
        [SerializeField] private LayerMask _stabiliserLayers;

        [SerializeField] private float _maximumDistance;

        [SerializeField] private Transform _connectionPoint;

        [SerializeField] private ForceCalculator _forceCalculator;
        [SerializeField] private HookDrawer _hookDrawer;

        [SerializeField] private HookDrawer[] _stabilisers;
        [SerializeField] private List<Vector2> _stabiliserConnections;

        private SpringJoint2D _springJoint;
        private InputReader _inputReader;
        private Rigidbody2D _connectedRB;

        private bool _attacking;
        private bool _connected;
        private bool _awaitingConnection;

        private Vector2 _aimDirection;
        private float _gravityScaleOfObject;

        private void Awake()
        {
            _springJoint = GetComponent<SpringJoint2D>();
            _inputReader = GetComponent<InputReader>();
        }

        private void Start()
        {
            ToggleJoint(false);
        }

        private void ToggleJoint(bool val)
        {
            _springJoint.enabled = val;
            _springJoint.connectedAnchor = transform.position;
            _springJoint.frequency = _minFreq;

            if (_attacking != val)
            {
                DeactivateHook();
            }

            _attacking = val;

            foreach (HookDrawer draw in _stabilisers)
            {
                draw.ToggleRenderer(val);
            }
        }

        private void Update()
        {
            if (_inputReader.InputData.LockPressed)
            {
                ToggleJoint(true);
                FindStabiliserConnections();
            }
            if (!_inputReader.InputData.LockPressed && !_inputReader.InputData.LockHeld)
            {
                ToggleJoint(false);
            }
            if (_springJoint.enabled && _springJoint.frequency < _maxFreq)
            {
                UpdateSpringJointFrequency();
            }

            if (_attacking)
            {
                GetAimDirection();
                ShootStabilisers();

                if (_inputReader.InputData.ShootPressed)
                {
                    AimedAtValidSurface();
                }

                if (!_inputReader.InputData.ShootPressed && !_inputReader.InputData.ShootHeld && _connected)
                {
                    DeactivateHook();
                }

                if (_awaitingConnection)
                {
                    _connected = _hookDrawer.FireHook(_connectionPoint.position);

                    if (_connected)
                    {
                        _awaitingConnection = false;
                    }
                }

                if (_connected)
                {
                    _hookDrawer.DrawHook(transform.position, _connectionPoint.position);
                    ApplyVelocity();
                    ManageHeldGun();
                }
            }
        }

        private void UpdateSpringJointFrequency()
        {
            _springJoint.frequency += Time.deltaTime * _freqRateOfChange;

            if (_springJoint.frequency > _maxFreq)
            {
                _springJoint.frequency = _maxFreq;
            }
        }

        private void FindStabiliserConnections()
        {
            float maxAngle = 90;
            _stabiliserConnections.Clear();

            foreach (HookDrawer tent in _stabilisers)
            {
                float angle = Random.Range(maxAngle - 90, maxAngle);
                Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

                RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, _maximumDistance, _stabiliserLayers);

                if (hit.collider != null)
                {
                    _stabiliserConnections.Add(hit.point);
                }

                maxAngle += 90;
            }
        }

        private void ShootStabilisers()
        {
            int index = 0;
            foreach (HookDrawer draw in _stabilisers)
            {
                draw.FireHook(_stabiliserConnections[index]);
                index++;
            }
        }

        private void GetAimDirection()
        {
            Vector2 mousePos = _inputReader.InputData.Aim;

            _aimDirection = (mousePos - (Vector2)transform.position).normalized;
        }

        private void UpdateConnectionPoint(Vector2 position)
        {
            _connectionPoint.position = position;
        }

        private void AimedAtValidSurface()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, _aimDirection, _maximumDistance, _validConnectionLayers);

            if (hit.collider != null)
            {
                UpdateConnectionPoint(hit.point);
                _connectionPoint.parent = hit.collider.transform;
                _connectedRB = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                _gravityScaleOfObject = _connectedRB.gravityScale;
                _connectedRB.gravityScale = 0;
                _awaitingConnection = true;
                _hookDrawer.ToggleRenderer(true);
                _forceCalculator.gameObject.SetActive(true);
            }
        }

        private void DeactivateHook()
        {
            _forceCalculator.gameObject.SetActive(false);
            _hookDrawer.ToggleRenderer(false);
            if (_connectedRB != null)
            {
                _connectedRB.gravityScale = _gravityScaleOfObject;
                LaunchObject();
            }
            _connected = false;
            _awaitingConnection = false;
        }

        private void ApplyVelocity()
        {
            _connectedRB.velocity = -_maxObjectMoveSpeed * _forceCalculator.AppliedForceDirection * _forceCalculator.AppliedForceScaler;
        }

        private void LaunchObject()
        {
            _connectedRB.AddForce(-1 * _forceCalculator.AppliedForceDirection * _maximumThrowForce * _forceCalculator.AppliedForceScaler, ForceMode2D.Impulse);
        }

        private void ManageHeldGun()
        {
            var gunCheck = _connectedRB.gameObject.GetComponent<GunFire>();

            if (gunCheck)
            {
                Vector2 pos = transform.position;
                Vector2 dir = (Vector2)_connectionPoint.position - pos;
                _connectedRB.gameObject.transform.rotation = Quaternion.FromToRotation(Vector3.down, dir);
                gunCheck.AutoFire(pos); //As long as the player cannot pick up and fire grenades, the actual value of the parameter here doesn't matter
            }
        }
    }
}
