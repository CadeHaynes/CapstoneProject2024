using System.Collections;
using System.Collections.Generic;
using Cade.Enemy;
using UnityEngine;

namespace Tentacle
{
    public class AttackHandler : MonoBehaviour
    {
        [SerializeField] LayerMask _grabbableObjectLayer;

        [SerializeField] private float _maxForceDistance;
        [SerializeField] private float _maxStrongForce;
        [SerializeField] private float _maxWeakForce;
        [SerializeField] private float _maxObjectMoveSpeed;
        [SerializeField] private float _incrementRate;

        private TentacleHandler _tentacleHandler;
        private InputReader _inputReader;
        private ForceIndicatorHandler _forceIndicator;

        private FixedJoint2D _joint;

        private GameObject _connectedObject;
        private Rigidbody2D _rb;

        private float _appliedForcePercentage;
        private Vector2 _appliedForceDirection;
        private float _gravScale;
        private Vector2 _currentEndPoint;

        private bool _validObject;
        private bool _grab;
        private bool _connected;

        private void Awake()
        {
            _tentacleHandler = GetComponent<TentacleHandler>();
            _inputReader = _tentacleHandler.InputReader;

            _joint = GetComponent<FixedJoint2D>();
        }

        private void Start()
        {
            _forceIndicator = _tentacleHandler.ForceIndicator;
        }

        private void OnEnable()
        {
            _joint.connectedAnchor = transform.position;
            _joint.enabled = true;
        }

        private void OnDisable()
        {
            _joint.enabled = false;
            if (_forceIndicator)
            {
                _forceIndicator.gameObject.SetActive(false);
            }
            _rb.gravityScale = _gravScale;
            _grab = false;
            _connected = false;
        }

        private void Update()
        {
            AimingAtValidObject();
            AttemptTentacleConnection();

            HandleForceIndicatorState();
            GetAppliedForceFraction();
            GetForceDirection();

            if (_connectedObject.tag == "Enemy")
            {
                _appliedForcePercentage *= 2;
            }

            AttemptLaunch();
            ApplyVelocity();

            HandleShootTime();
            _tentacleHandler.DrawLine(transform.position, _currentEndPoint, _grab);

            ManageHeldGun();
        }
        private void AimingAtValidObject()
        {
            _validObject = _tentacleHandler.AimingAtValidSurface(_grabbableObjectLayer);
        }
        private void AttemptTentacleConnection()
        {
            if (_inputReader.InputData.ShootPressed && _validObject)
            {
                _connectedObject = _tentacleHandler.ConnectedObject;
                _rb = _connectedObject.GetComponent<Rigidbody2D>();
                _gravScale = _rb.gravityScale;
                _grab = true;
            }
        }

        /*
         * Activates or deactivates the force indicator object based on player inputs
         * 
         * If the player has successfuly made a shot then the indicator will be activated.
         * Once the player releases the shoot button is will be set to inactive.
         */
        private void HandleForceIndicatorState()
        {
            if (_inputReader.InputData.ShootPressed && _grab)
            {
                _forceIndicator.transform.position = _inputReader.InputData.Aim;
                _forceIndicator.gameObject.SetActive(true);
            }
            else if (!_inputReader.InputData.ShootHold)
            {
                _forceIndicator.gameObject.SetActive(false);
            }
        }

        /*
        * Determines the percentage of the maximum force to be applied
        * 
        * Calculates the percentage distance of the maximum allowed distance away from the force indicator.
        * It is clamped between the values 0 and 1.
        */
        private void GetAppliedForceFraction()
        {
            _appliedForcePercentage = _forceIndicator.CalculateAppliedForceFraction();
        }

        /*
         * Determines the direction that the forces need to be applied in.
         * 
         * Calculates the direction of the mouse position from the centre of the force indicator. 
         * This will be used to apply constant forces for swining and launch forces on release.
         */
        private void GetForceDirection()
        {
            _appliedForceDirection = _forceIndicator.CalculateForceDirection();
        }

        /*
         * This method adds an impulse force when the player releases the shoot input.
         * 
         * It calculates the direction along the tentacle.
         * Then it calculates the components of force in the parallel and perpendicular direction for the force vector between the mouse and the force indicator.
         * It then applies an impulse force based on the relative fraction of force to apply.
         */
        private void AttemptLaunch()
        {
            if (!_inputReader.InputData.ShootHold && _grab)
            {
                _rb.gravityScale = _gravScale;
                _rb.AddForce(-1 * _appliedForceDirection * _maxStrongForce * _appliedForcePercentage, ForceMode2D.Impulse);
                _connected = false;
                _grab = false;
            }
        }

        private void ApplyVelocity()
        {
            if (_connected)
            {
                _rb.gravityScale = 0;
                _rb.velocity = -_maxObjectMoveSpeed * _appliedForceDirection * _appliedForcePercentage;
            }
        }

        private void HandleShootTime()
        {
            if (!_grab)
            {
                return;
            }
            if (_inputReader.InputData.ShootPressed)
            {
                _currentEndPoint = transform.position;
            }
            if (_inputReader.InputData.ShootHold && _grab)
            {
                _currentEndPoint = Vector2.MoveTowards(_currentEndPoint, _connectedObject.transform.position, Time.deltaTime * _incrementRate);
            }
            if (Vector2.Distance(_connectedObject.transform.position, _currentEndPoint) < 0.05 && _grab)
            {
                _connected = true;
            }
        }

        //ManageHeldGun simply rotates a held gun away from the player, and then calls a timed "fire" method
        private void ManageHeldGun()
        {
            if (!_grab)
            {
                return;
            }

            var gunCheck = _connectedObject.GetComponent<GunFire>();

            if (gunCheck)
            {
                Vector2 pos = transform.position;
                Vector2 dir = _currentEndPoint - pos;
                _connectedObject.transform.rotation = Quaternion.FromToRotation(Vector3.down, dir);
                gunCheck.AutoFire(pos); //As long as the player cannot pick up and fire grenades, the actual value of the parameter here doesn't matter
            }
        }
    }
}
