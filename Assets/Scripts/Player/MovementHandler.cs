using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tentacle
{
    public class MovementHandler : MonoBehaviour
    {
        [SerializeField] private LayerMask _validConnectionLayer;

        [SerializeField] private float _incrementRate;

        [SerializeField] private float _maxForceDistance;
        [SerializeField] private float _maxAppliedForce;
        [SerializeField] private float _maxStrongForce;
        [SerializeField] private float _maxWeakForce;

        [SerializeField] private float _climbDropCone;
        [SerializeField] private float _maxClimbFallSpeed;

        private TentacleHandler _tentacleHandler;
        private InputReader _inputReader;
        private ForceIndicatorHandler _forceIndicator;

        private Rigidbody2D _rb;
        private DistanceJoint2D _joint;
        private ConstantForce2D _constForce;
        

        private float _appliedForcePercentage;
        private Vector2 _appliedForceDirection;

        private Vector2 _currentEndPoint;

        private bool _validSurface;
        private bool _connected;

        private void Awake()
        {
            _tentacleHandler = GetComponent<TentacleHandler>();
            _inputReader = _tentacleHandler.InputReader;
            _forceIndicator = _tentacleHandler.ForceIndicator;

            _rb = GetComponent<Rigidbody2D>();
            _joint = GetComponent<DistanceJoint2D>();
            _constForce = GetComponent<ConstantForce2D>();

            _forceIndicator.SetForceInformation(_maxForceDistance);
        }

        private void OnDisable()
        {
            _tentacleHandler.DrawLine(Vector2.zero, Vector2.zero, false);
            _joint.enabled = false;
            _constForce.force = Vector2.zero;
            _forceIndicator.gameObject.SetActive(false);
        }

        private void Update()
        {
            AimingAtValidSurface();
            AttemptTentacleConnection();

            HandleForceIndicatorState();
            GetAppliedForceFraction();
            GetForceDirection();
            ApplyConstantHoriztonalForce();
            AttemptLaunch();

            HandleShootTime();

            _tentacleHandler.DrawLine(transform.TransformPoint(_joint.anchor), _currentEndPoint, _joint.enabled);
        }

        /*
         * This method is called every physics step
         * We want to call the handle vertical force here as it is incrementing a value that will affect the physics of the object.
         * In order to keep it consistent across all framerates we should call it on the physics step.
         */
        private void FixedUpdate()
        {
            //HandleVerticalForce();
        }

        private void AimingAtValidSurface()
        {
            _validSurface = _tentacleHandler.AimingAtValidSurface(_validConnectionLayer);
        }

        private void AttemptTentacleConnection()
        {
            if (_inputReader.InputData.ShootPressed && _validSurface)
            {
                _joint.connectedAnchor = _tentacleHandler.ConnectionPoint;
                _joint.maxDistanceOnly = true;
                _joint.enabled = true;
                _connected = false;
            }

            if (!_inputReader.InputData.ShootHold)
            {
                _joint.enabled = false;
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
            if (_inputReader.InputData.ShootPressed && _joint.enabled)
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
         * While the player holds the shoot input we want to allow them to add forces to control the player.
         * By moving the mouse left of the force indicator we want to apply a force right, and vice versa.
         * This behaviour allows the player to build momentum while connected.
         * 
         * This is done by determinging whether or not the player is currently connected.
         * If we are then we can apply a force in the applied force direction with a magnitude of the max allowed force multiploed by the applied force fraction.
         * This gives us the relative force to be applied to the player.
         */
        private void ApplyConstantHoriztonalForce()
        {
            float horizontalForceFraction = _forceIndicator.CalculateHorizontalForceFraction();

            if (_inputReader.InputData.ShootHold && _connected)
            {
                _constForce.force = new Vector2(_maxAppliedForce * horizontalForceFraction, 0);
            }
            else
            {
                _constForce.force = Vector2.zero;
            }
        }

        /*
         * This method handles when the player drags the mouse up and down from the reticle
         * The player will lengthen or shorten the tentacle
         */
        //private void HandleVerticalForce()
        //{
        //    float verticalForceFraction = _forceIndicator.CalculateVerticalForceFraction();

        //    float angle = Vector2.Angle(_appliedForceDirection, _forceIndicator.transform.up);

        //    if (angle < (180 - _climbDropCone / 2) && angle > (_climbDropCone / 2))
        //    {
        //        verticalForceFraction = 0;
        //    }

        //    if (_inputReader.InputData.ShootHold && _connected)
        //    {
        //        _joint.distance += _maxClimbFallSpeed * verticalForceFraction;
        //    }
        //}

        /*
         * This method adds an impulse force when the player releases the shoot input.
         * 
         * It calculates the direction along the tentacle.
         * Then it calculates the components of force in the parallel and perpendicular direction for the force vector between the mouse and the force indicator.
         * It then applies an impulse force based on the relative fraction of force to apply.
         */
        private void AttemptLaunch()
        {
            if (_connected && !_inputReader.InputData.ShootHold)
            {
                Vector2 connectedDirection = -transform.position;
                connectedDirection += _joint.connectedAnchor;
                connectedDirection.Normalize();

                Vector2 parallelComponent = (Vector2.Dot(_appliedForceDirection, connectedDirection) / Vector2.SqrMagnitude(connectedDirection)) * connectedDirection;

                Vector2 perpendicularComponent = _appliedForceDirection - parallelComponent;

                if (Vector2.Angle(parallelComponent, connectedDirection) > 45)
                {
                    parallelComponent = Vector2.zero;
                }

                _rb.AddForce((parallelComponent * _maxStrongForce + perpendicularComponent * _maxWeakForce) * _appliedForcePercentage, ForceMode2D.Impulse);
                _connected = false;
            }
        }

        /*
         * This method handles the incrementation of the tentacle sprite towards the connected anchor
         */
        private void HandleShootTime()
        {
            if (_inputReader.InputData.ShootPressed)
            {
                _currentEndPoint = transform.position;
                _joint.distance = 10000;
            }
            if (_inputReader.InputData.ShootHold && _joint.enabled)
            {
                _currentEndPoint = Vector2.MoveTowards(_currentEndPoint, _joint.connectedAnchor, Time.deltaTime * _incrementRate);
            }
            if (Vector2.Distance(_joint.connectedAnchor, _currentEndPoint) < 0.05 && !_connected && _inputReader.InputData.ShootHold)
            {
                Debug.Log(transform.position);
                Debug.Log(_joint.connectedAnchor);
                Debug.Log(Vector2.Distance(transform.position, _joint.connectedAnchor));

                _joint.distance = Vector2.Distance(transform.position, _joint.connectedAnchor);
                _connected = true;
            }
        }
    }
}