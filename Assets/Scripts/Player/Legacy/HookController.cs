//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//namespace PlayerMovement
//{
//    public class HookController : MonoBehaviour
//    {
//        /// <summary>
//        /// This class will be used to create the fluid movement
//        /// The movement system creates pendulum physics
//        /// </summary>

//        #region Inspector Variables
//        //Modifiable variables in the Unity Editor
//        [Header("HOOK VARIABLES")]
//        [Tooltip("The maximum force applied by the movement of the mouse")]
//        [SerializeField] private float _reticleMaxHoriztonalForce;
//        [SerializeField] private float _reticleMaxLaunchForce;
//        [SerializeField] private float _reticleMaxDistance;
//        [SerializeField] private float _spring;
//        [SerializeField] private float _damper;
//        [Tooltip("The layer(s) that the hook registers a hit on.")]
//        [SerializeField] private LayerMask _hookableLayer;

//        [Header("EXTERNAL COMPONENTS")]
//        [Tooltip("The object in the heirachy that contains the InputReader component.")]
//        [SerializeField] private InputReader _inputReader;
//        [SerializeField] private GameObject _targetSprite;
//        [SerializeField] private GameObject _reticle;
//        #endregion

//        #region External References
//        //External References to other Components
//        //Reference to unity's rigidbody component
//        private Rigidbody _rb;
//        //Reference to unity's constant force component
//        private ConstantForce _force;
//        //Reference to unity's spring joint component
//        private SpringJoint _springJoint;

//        private LineRenderer _lineRenderer;
//        #endregion

//        #region Data Variables
//        //The direction from the player to the mouse
//        private Vector2 _aimDirection;
//        //The point in which the player has hit a valid wall
//        private Vector3 _connectionPoint;
//        //The state if the player is aiming at a valid wall
//        private bool _validTarget = false;
//        private float _reticleDistancePercentage;
//        private Vector2 _reticleDirection;
//        private bool _readyForLaunch;
//        #endregion

//        private void Awake()
//        {
//            //Initialise the external references
//            _rb = GetComponent<Rigidbody>();
//            _force = GetComponent<ConstantForce>();
//            _springJoint = GetComponent<SpringJoint>();
//            _lineRenderer = GetComponent<LineRenderer>();
//        }

//        private void Update()
//        {
//            CalculateAimDirection();
//            FindConnectionPoint();
//            HandleTargetIndicator();
//            AttemptShootHook();
//            DrawLine();

//            HandleReticleState();
//            CalculateReticleDirection();
//            CalculateReticleMultiplier();
//            ApplyHorizontalForce();
//            AttemptLaunch();
//        }

//        private void CalculateAimDirection()
//        {
//            //Determines which way the player is aiming towards.
//            //Calculated by subtracting the players current position from the current mouse position.
//            Vector3 direction = _inputReader.InputData.Aim - transform.position;
//            _aimDirection = direction;
//            _aimDirection.Normalize();
//        }

//        private void FindConnectionPoint()
//        {
//            //Determines whether or not the player is aiming at a valid surface or not.
//            RaycastHit hit;
//            if (Physics.Raycast(transform.position, _aimDirection, out hit, 100, _hookableLayer))
//            {
//                _connectionPoint = hit.point;
//                _validTarget = true;
//            }
//            else
//            {
//                _validTarget = false;
//            }
//        }

//        private void HandleTargetIndicator()
//        {
//            //Controls where the target indicator appears and handles the conditions for which to show the target to the player
//            if (_validTarget && !_inputReader.InputData.ShootHold)
//            {
//                _targetSprite.transform.position = _connectionPoint;
//                _targetSprite.SetActive(true);
//            }
//        }

//        private void AttemptShootHook()
//        {
//            //Reads the player inputs and determines whether or not a successful shot has been made.
//            if (_inputReader.InputData.ShootPressed && _validTarget)
//            {
//                _springJoint.autoConfigureConnectedAnchor = false;
//                _springJoint.connectedAnchor = _connectionPoint;
//                _springJoint.spring = _spring;
//                _springJoint.damper = _damper;
//                _springJoint.maxDistance = Vector2.Distance(transform.position, _connectionPoint);
//                _readyForLaunch = true;
//            }

//            if (!_inputReader.InputData.ShootHold)
//            {
//                _springJoint.maxDistance = Mathf.Infinity;
//                _springJoint.spring = 0;
//                _springJoint.damper = 0;
//            }
//        }

//        private void HandleReticleState()
//        {
//            if (_inputReader.InputData.ShootPressed)
//            {
//                _reticle.transform.position = _inputReader.InputData.Aim;
//                _reticle.SetActive(true);
//            }
//            else if (!_inputReader.InputData.ShootHold)
//            {
//                _reticle.SetActive(false);
//            }
//        }

//        private void CalculateReticleMultiplier()
//        {
//            _reticleDistancePercentage = Vector2.Distance(_reticle.transform.position, _inputReader.InputData.Aim) / _reticleMaxDistance;
//            _reticleDistancePercentage = Mathf.Clamp( _reticleDistancePercentage, 0, 1 );
//        }

//        private void CalculateReticleDirection()
//        {
//            _reticleDirection = _reticle.transform.position - _inputReader.InputData.Aim;
//            _reticleDirection.Normalize();
//        }

//        private void ApplyHorizontalForce()
//        {
//            if (_inputReader.InputData.ShootHold)
//            {
//                _force.force = new Vector3(_reticleMaxHoriztonalForce * _reticleDistancePercentage * Mathf.Sign(_reticleDirection.x), 0, 0);
//            }
//            else
//            {
//                _force.force = Vector3.zero;
//            }
//        }

//        private void AttemptLaunch()
//        {
//            if (_readyForLaunch && !_inputReader.InputData.ShootHold)
//            {
//                //Execute launch
//                _rb.AddForce(_reticleMaxLaunchForce * _reticleDistancePercentage * _reticleDirection, ForceMode.Impulse);
//                _readyForLaunch = false;
//            }
//        }

//        private void DrawLine()
//        {
//            if (_validTarget && _inputReader.InputData.ShootHold)
//            {
//                _lineRenderer.enabled = true;
//                Vector3[] positions = new Vector3[] { transform.position, _targetSprite.transform.position };
//                _lineRenderer.SetPositions(positions);
//            }
//            else
//            {
//                _lineRenderer.enabled = false;
//            }
//        }
//    }
//}
