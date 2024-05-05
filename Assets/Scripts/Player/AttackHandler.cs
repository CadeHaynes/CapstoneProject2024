using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tentacle
{
    public class AttackHandler : MonoBehaviour
    {
        [SerializeField] LayerMask _grabbableObjectLayer;

        [SerializeField] private float _maxForceDistance;
        [SerializeField] private float _maxStrongForce;
        [SerializeField] private float _maxWeakForce;

        private TentacleHandler _tentacleHandler;
        private InputReader _inputReader;
        private ForceIndicatorHandler _forceIndicator;

        private FixedJoint2D _joint;

        private GameObject _connectedObject;
        private Rigidbody2D _rb;

        private float _appliedForcePercentage;
        private Vector2 _appliedForceDirection;

        private bool _validObject;
        private bool _grab;

        private void Awake()
        {
            _tentacleHandler = GetComponent<TentacleHandler>();
            _inputReader = _tentacleHandler.InputReader;
            _forceIndicator = _tentacleHandler.ForceIndicator;

            _joint = GetComponent<FixedJoint2D>();

            _forceIndicator.SetForceInformation(_maxForceDistance);
        }

        private void OnEnable()
        {
            _joint.connectedAnchor = transform.position;
            _joint.enabled = true;
        }

        private void OnDisable()
        {
            _joint.enabled = false;
            _forceIndicator.gameObject.SetActive(false);
        }

        private void Update()
        {
            AimingAtValidObject();
            AttemptTentacleConnection();

            HandleForceIndicatorState();
            GetAppliedForceFraction();
            GetForceDirection();
            AttemptLaunch();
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
                _grab = true;
            }

            if (!_inputReader.InputData.ShootHold)
            {
                _grab = false;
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
            if (!_inputReader.InputData.ShootHold)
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
            }
        }
    }
}
