using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace PlayerMovement
{
    /*
     * This class handles the physics based movement.
     * It creates the tentacle and applies forces based on mouse position.
     */
    public class MovementHandler : MonoBehaviour
    {
        [Header("External References")]
        /*
         * _inputReader is a reference to the object that reads the inputs from the player.
         * _forceIndicator is a reference to the reticle game object that will be used to determine the aim direction.
         * _aimIndicator is a reference to the game object that shows the player where the tentcle will be attached.
         */
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private ForceIndicatorHandler _forceIndicator;
        [SerializeField] private GameObject _aimIndicator;

        [Header("Tentacle Attributes")]
        /*
         * _hookableLayer refers to the physics layers that the tentacle can grab onto
         * _maxReach refers to how far the tentacle is able to reach.
         * _incrementRate refers to how fast the tentacle extends out of the body.
         */
        [SerializeField] private LayerMask _hookableLayer;
        [SerializeField] private float _maxReach;
        [SerializeField] private float _incrementRate;
        [SerializeField] private float _climbDropCone;

        [Header("Force Attributes")]
        /*
         * _maxForceDistance refers to how far away the mouse needs to be away from the indicator to apply the maximum amount of force.
         * _maxAppliedForce refers to the strength at maximum distance is applied while the tentacle is connected.
         * _maxStrongForce refers to the force applied by push and pulling along the direction of the tentacle.
         * _maxWeakForce refers to the force applied by the push and pulling perpendicular to the direction of the tentacle.
         * _climbFallSpeed refers to the rate in which the player is able to increase or decrease the tentacle length.
         */
        [SerializeField] private float _maxForceDistance;
        [SerializeField] private float _maxAppliedForce;
        [SerializeField] private float _maxStrongForce;
        [SerializeField] private float _maxWeakForce;
        [SerializeField] private float _maxClimbFallSpeed;

        /*
         * _rb is a reference to the RigidBody2D component attached to the player.
         * _joint is a reference to the DistanceJoint2D component attached to the player object, it allows for the swining motion.
         * _constForce is a reference to the ConstantForce2D component attached to the player object, it allows for the player to control the swining motion.
         * _lineRenderer is a reference to the LineRenderer component attached to the player object, it allows the player to see the tentacle and where it is connected.
         */
        private Rigidbody2D _rb;
        private DistanceJoint2D _joint;
        private ConstantForce2D _constForce;
        private LineRenderer _lineRenderer;

        /*
         * _direction is a data variable that stores the direction from the player object to the mouse position.
         * _connectionPoint stores the position of the last valid connection point the player is looking at.
         */
        private Vector2 _direction;
        private Vector2 _connectionPoint;
        private Vector2 _endOfLine;

        /*
         * _appliedForceFraction is the calculated percentage of the mouse position relative to the maximum distance away. It stores the percentage of the forces to be applied.
         * _appliedForceDirection is the calculated direction from the player object to the force indicator, it is used to add forces to the player in that direction.
         */
        private float _appliedForceFraction;
        private Vector2 _appliedForceDirection;

        /*
         * _validSurface is a state varible which is true if the player is aimed at a valid surface
         * _attemptConnection is a state variable for when the player has shot at a valid surface but the tentacle is still travelling.
         * _connected is a state variable which is true if the player has an active tentacle connection.
         */
        private bool _validSurface;
        private bool _attemptConnection;
        private bool _connected;

        /*
         * Called when the script is being loaded.
         * 
         * This method is used to assign all external references that are not instantiated in the inspector.
         * If the _forceIndicator has not been assigned in the inspector then it will find the game object.
         */
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _joint = GetComponent<DistanceJoint2D>();
            _constForce = GetComponent<ConstantForce2D>();
            _lineRenderer = GetComponent<LineRenderer>();
            if (_forceIndicator == null)
            {
                _forceIndicator = GameObject.Find("ForceIndicator").GetComponent<ForceIndicatorHandler>();
            }
            _forceIndicator.SetForceInformation(_maxForceDistance);
        }

        /*
         * Called once per frame.
         * 
         * This method is used to handle all the calculations for direction and updating the applied force values.
         */
        private void Update()
        {
            CalculateAim();
            CheckValidSurface();

            AttemptHookConnection();

            HandleForceIndicatorState();
            GetAppliedForceFraction();
            GetForceDirection();
            ApplyConstantHoriztonalForce();
            AttemptLaunch();

            HandleDistance();
            DrawLine();
        }

        /*
         * This method is called every physics step
         * We want to call the handle vertical force here as it is incrementing a value that will affect the physics of the object.
         * In order to keep it consistent across all framerates we should call it on the physics step.
         */
        private void FixedUpdate()
        {
            HandleVerticalForce();
        }

        /*
         * This method determines the direcion that the player is aiming
         * 
         * The players position is subtracted from the current mouse position to determine the aim direction.
         * Direction from A to B = Vector B - Vector A
         */
        private void CalculateAim()
        {
            _direction = transform.position;
            _direction = _inputReader.InputData.Aim - _direction;
            _direction.Normalize();
        }

        /* 
         * This method determines whether the player is aimed at a valid hookable surface.
         * 
         * A raycast is called in the current aim direction only checking the valid layers defined in the inspector.
         * If a valid surface is detected then _connectionPoint is updated to the point the ray hit and the _validSurface state is set to true.
         */
        private void CheckValidSurface()
        {
            RaycastHit2D[] hit = new RaycastHit2D[1];
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(_hookableLayer);
            if (Physics2D.Raycast(transform.position, _direction, filter, hit, _maxReach) > 0)
            {
                _connectionPoint = hit[0].point;
                _validSurface = true;
            }
            else
            {
                _validSurface = false;
            }
        }

        /*
         * Determines whether a player wants to fire the hook.
         * 
         * If the player has pressed the shoot input and is aimed at a valid surface then we will enable the fixed distance joint.
         * The fixed distance joint's attributes are updated depending on where the player has aimed and where the player is.
         */
        private void AttemptHookConnection()
        {
            if (_inputReader.InputData.ShootPressed && _validSurface)
            {
                _joint.connectedAnchor = _connectionPoint;
                _joint.maxDistanceOnly = true;
                _attemptConnection = true;
                _joint.enabled = true;
            }

            if (!_inputReader.InputData.ShootHold)
            {
                _joint.enabled = false;
                _attemptConnection = false;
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
            if (_inputReader.InputData.ShootPressed && _attemptConnection)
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
            _appliedForceFraction = _forceIndicator.CalculateAppliedForceFraction();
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
                _constForce.force = new Vector2(_maxAppliedForce * horizontalForceFraction * Mathf.Sign(_appliedForceDirection.x), 0);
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
        private void HandleVerticalForce()
        {
            float verticalForceFraction = _forceIndicator.CalculateVerticalForceFraction();

            float angle = Vector2.Angle(_appliedForceDirection, _forceIndicator.transform.up);

            if (angle < (180 - _climbDropCone/2) && angle > (_climbDropCone / 2))
            {
                verticalForceFraction = 0;
            }

            if (_inputReader.InputData.ShootHold && _connected)
            {
                _joint.distance += _maxClimbFallSpeed * verticalForceFraction;
            }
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
            if (_connected && !_inputReader.InputData.ShootHold)
            {
                Vector2 connectedDirection = -transform.position;
                connectedDirection += _joint.connectedAnchor;
                connectedDirection.Normalize();

                Vector2 parallelComponent = (Vector2.Dot(_appliedForceDirection, connectedDirection)/Vector2.SqrMagnitude(connectedDirection))*connectedDirection;

                Vector2 perpendicularComponent = _appliedForceDirection - parallelComponent;

                if (Vector2.Angle(parallelComponent, connectedDirection) > 45)
                {
                    parallelComponent = Vector2.zero;
                }

                _rb.AddForce((parallelComponent * _maxStrongForce + perpendicularComponent * _maxWeakForce) * _appliedForceFraction, ForceMode2D.Impulse);
                _connected = false;
            }
        }

        /*
        * This method handles the tentacle sprite. 
        * It is drawn when the player successfully makes a connection.
        */
        private void DrawLine()
        {
            if (_inputReader.InputData.ShootHold && _attemptConnection)
            {
                _lineRenderer.enabled = true;

                Vector3[] positions = new Vector3[] { transform.TransformPoint(_joint.anchor), _endOfLine };
                _lineRenderer.SetPositions(positions);
            }
            else
            {
                _lineRenderer.enabled = false;
            }
        }

        /*
         * This method handles the incrementation of the tentacle sprite towards the connected anchor
         */
        private void HandleDistance()
        {
            if (_inputReader.InputData.ShootPressed)
            {
                _endOfLine = transform.position;
                _joint.distance = 100000;
            }
            if (_inputReader.InputData.ShootHold && _attemptConnection)
            {
                _endOfLine = Vector2.MoveTowards(_endOfLine, _joint.connectedAnchor, Time.deltaTime * _incrementRate);
            }
            if (Vector2.Distance(_joint.connectedAnchor, _endOfLine) < 0.05 && _joint.distance > 10000)
            {
                _joint.distance = Vector2.Distance(transform.position, _connectionPoint);
                _connected = true;
            }
        }
    }
}