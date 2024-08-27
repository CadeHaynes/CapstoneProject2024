using Enemy;
using PlayerHealth;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

namespace Player
{
    public class HookGrabber : MonoBehaviour
    {
        [SerializeField] private LayerMask _validObjectLayers;
        [SerializeField] private LayerMask _detectableLayers;
        [SerializeField] private LayerMask _stabilisierLayers;

        [SerializeField] private Transform _connectionPoint;

        [SerializeField] private HookDrawer _drawer;
        [SerializeField] private HookDrawer[] _stabilisers;
        [SerializeField] private PlayerStatManager _stats;

        [SerializeField] private float _maximumDistance;
        [SerializeField] private float _minimumFrequency;
        [SerializeField] private float _maximumFrequency;
        [SerializeField] private float _frequencyRateOfChange;
        [SerializeField] private float _maximumMoveForce;
        [SerializeField] private float _maximumLaunchForce;
        [SerializeField] private float _checksPerSegment;
        [SerializeField] private float _slowDownRate;
        [SerializeField] private float _lockedInStrength;
        [SerializeField] private float _velocityCap;
        [SerializeField] private bool _stabilised;

        private InputReader _inputReader;
        private StateManager _playerState;
        private CrosshairController _crosshairController;
        private ForceCalculator _forceCalculator;
        private PlayerHealth.PlayerHazardController _playerHazardController;

        private Rigidbody2D _rb;
        private ConstantForce2D _constantForce;
        private SpringJoint2D _springJoint;

        private Rigidbody2D _connectedRB;
        private ConstantForce2D _connectedCF;
        private List<Vector2> _stabiliserConnectionPoints;
        //Fmod sounds
        [SerializeField] private EventReference tentGrabSound, tentShootSound;


        private void Awake()
        {
            _inputReader = GetComponent<InputReader>();
            _playerState = GetComponent<StateManager>();
            _crosshairController = GetComponent<CrosshairController>();
            _forceCalculator = GetComponent<ForceCalculator>();
            _playerHazardController = GetComponent<PlayerHealth.PlayerHazardController>();

            _rb = GetComponent<Rigidbody2D>();
            _constantForce = GetComponent<ConstantForce2D>();
            _springJoint = GetComponent<SpringJoint2D>();

            _stabiliserConnectionPoints = new List<Vector2>();

            _validObjectLayers = _stats.ValidGrabbingLayers;
            _detectableLayers = _stats.GrabbingDetectableLayers;
            _stabilisierLayers = _stats.StabiliserLayers;

            _maximumDistance = _stats.MaximumDistance;
            _minimumFrequency = _stats.MinimumFrequency;
            _maximumFrequency = _stats.MaximumFrequency;
            _frequencyRateOfChange = _stats.FrequencyRateOfChange;
            _maximumMoveForce = _stats.MaximumMoveForce;
            _maximumLaunchForce = _stats.MaximumLaunchForce;
            _checksPerSegment = _stats.ChecksPerSegment;
            _slowDownRate = _stats.SlowDownRate;
            _lockedInStrength = _stats.LockedInStrength;
            _stabilised = false;
        }

        private void Start()
        {
            ToggleJoint(false);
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
                _stabilised = false;
            }

            if (_springJoint.enabled && _springJoint.frequency < _maximumFrequency)
            {
                UpdateSpringJointFrequency();
            }

            if (_playerState.Locked)
            {
                FireStabilisers();
            }

            if (_inputReader.InputData.GrabPressed && !_playerState.GrabConnected)
            {
                DetectSurface();
            }

            if (_playerState.Grabbing)
            {
                if (MenuState.ToggleGrab)
                {
                    if (_inputReader.InputData.GrabPressed && _playerState.GrabConnected)
                    {
                        DeactivateHook();
                    }
                }
                else if (!_inputReader.InputData.GrabPressed && !_inputReader.InputData.GrabHeld)
                {
                    DeactivateHook();
                }

                if (_playerState.AwaitingGrabConnection)
                {
                    _playerState.GrabConnected = _drawer.FireHook(transform.position, _connectionPoint.position);

                    if (_playerState.GrabConnected)
                    {
                        //Play Sound
                        AudioManager.instance.PlayOneShot(tentGrabSound, this.transform.position);
                        _playerState.AwaitingGrabConnection = false;
                    }
                }

                if (_playerState.GrabConnected)
                {
                    _drawer.DrawHook(transform.position, _connectionPoint.position);
                    ApplyMovementForce();
                    ManageHeldGun();

                    if (_constantForce.force.magnitude > 0.0f)
                    {
                        _playerHazardController.Detach();
                    }
                }
            }
        }

        private void ToggleJoint(bool val)
        {
            _springJoint.enabled = val;
            _springJoint.connectedAnchor = transform.position;
            _springJoint.frequency = _minimumFrequency;

            foreach (HookDrawer draw in _stabilisers)
            {
                draw.ToggleRenderer(val);
            }

            _playerState.Locked = val;
        }

        private void UpdateSpringJointFrequency()
        {
            _springJoint.frequency += Time.deltaTime * _frequencyRateOfChange;

            if (_springJoint.frequency > _maximumFrequency)
            {
                _springJoint.frequency = _maximumFrequency;
            }
        }

        private void FindStabiliserConnections()
        {
            _stabiliserConnectionPoints.Clear();

            float searchAngle = 360 / _stabilisers.Length;

            float checkAngle = searchAngle / _checksPerSegment;

            for (int i = 0; i < _stabilisers.Length; i++)
            {
                float minDist = float.MaxValue;
                Vector2 closestPoint = Vector2.zero;

                for (int j = 0; j < _checksPerSegment; j++)
                {
                    float angle = searchAngle * i + checkAngle * j;
                    Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

                    RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, _maximumDistance, _stabilisierLayers);

                    if (hit.collider != null)
                    {
                        if (hit.distance < minDist)
                        {
                            minDist = hit.distance;
                            closestPoint = hit.point;
                        }
                    }
                }

                //Play Sound
                AudioManager.instance.PlayOneShot(tentShootSound, this.transform.position);
                _stabiliserConnectionPoints.Add(closestPoint);
            }
        }

        private void FireStabilisers()
        {
            int index = 0;

            foreach (HookDrawer draw in _stabilisers)
            {
                if (draw.Straighten)
                {
                    draw.DrawHook(transform.position, _stabiliserConnectionPoints[index]);
                }
                else
                {
                    draw.FireHook(transform.position, _stabiliserConnectionPoints[index]);
                }
                index++;
                if (!_stabilised)
                {
                    //Play Sound
                    AudioManager.instance.PlayOneShot(tentGrabSound, this.transform.position);
                }
            }
            _stabilised = true;
        }

        private void UpdateConnectionPoint(Vector2 position)
        {
            _connectionPoint.position = position;
        }

        private void DetectSurface()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, _crosshairController.AimDirection, _maximumDistance, _detectableLayers);

            if (hit.collider != null && UnityExtensions.IsInLayerMask(_validObjectLayers, hit.collider.gameObject.layer))
            {
                UpdateConnectionPoint(hit.point);
                _connectionPoint.parent = hit.collider.transform;
                _connectedRB = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                _connectedCF = hit.collider.gameObject.GetComponent<ConstantForce2D>();
                if (_connectedCF == null)
                {
                    _connectedCF = hit.collider.gameObject.AddComponent<ConstantForce2D>();
                }
                _playerState.AwaitingGrabConnection = true;
                _playerState.Grabbing = true;
                _drawer.ToggleRenderer(true);
            }
            //Play Sound
            AudioManager.instance.PlayOneShot(tentShootSound, this.transform.position);
        }

        private void DeactivateHook()
        {
            _constantForce.force = Vector2.zero;

            if (_connectedRB != null)
            {
                _connectedCF.force = Vector2.zero;
                LaunchObject();
            }

            _playerState.Grabbing = false;

            _playerState.GrabConnected = false;
            _playerState.AwaitingGrabConnection = false;

            _drawer.ToggleRenderer(false);
        }

        private void ApplyMovementForce()
        {
            float massDifference = _playerState.Locked ? _lockedInStrength * _connectedRB.mass : _forceCalculator.PlayerMass - _connectedRB.mass;

            Rigidbody2D target = _connectedRB;

            ConstantForce2D constantForce = _connectedCF;

            constantForce.force = target.mass * -Physics2D.gravity * target.gravityScale;

            Vector2 velocity = _forceCalculator.GrabForceScaler * _crosshairController.AimDirection * _maximumMoveForce;

            if (_forceCalculator.GrabForceScaler < 0.01f)
            {
                Vector2 slowDownVelocity = velocity;
                slowDownVelocity -= velocity.normalized * _slowDownRate * Time.fixedDeltaTime;

                if (slowDownVelocity.magnitude > velocity.magnitude)
                {
                    velocity = Vector2.zero;
                }
                else
                {
                    velocity = slowDownVelocity;
                }
            }

            target.velocity = velocity;
        }

        private void LaunchObject()
        {
            float massDifference = _playerState.Locked ? _lockedInStrength * _connectedRB.mass : _forceCalculator.PlayerMass - _connectedRB.mass;

            Vector2 appliedForce = _forceCalculator.GrabForceScaler * _crosshairController.AimDirection * _maximumLaunchForce * Mathf.Clamp(massDifference, 0, Mathf.Abs(massDifference));

            _connectedRB.AddForce(appliedForce, ForceMode2D.Impulse);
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
