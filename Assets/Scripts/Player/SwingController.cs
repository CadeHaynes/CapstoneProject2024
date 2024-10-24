using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Health;
using FMODUnity;

namespace Player
{
    public class SwingController : MonoBehaviour
    {
        /*
         * This class will be used to control the player's movement
         * It will determine when the player is allowed to swing
         * Calculate the forces on the player
         * Apply those forces to the player
         * Launch the player on release
         */

        /*
         * _statManager is a referce to the statManager class and provides the following configurable vairables:
         * -> ValidSwingConnectionLayers LayerMask
         * -> DetectableSwingLayers LayerMask
         * -> MaximumSwingReach float
         * -> MaximumSwingForce float
         * -> ExtensionRetractionZone float
         * -> ExtensionRetractionSpeed float
         * -> LaunchForce float
         * 
         * _connectionPoint is a reference to the invisible object that guides the tentacle
         * _tentacle is a reference to the script that will draw the swinging tentacle
         * _movementReticle is a reference to the reticle which indicates where the player is aiming their movement tenticle towards
         * _forceIndicatorPrefab is instantiated when an object is grabbed, to point an arrow in the direction the player is applying forces on themself
         * _controlPrompt is used to disable the swing controls (left stick and left trigger) when the player first successfully swings
         */
        [SerializeField] private StatManager _statManager;
        [SerializeField] private Transform _connectionPoint;
        [SerializeField] private TentacleDrawer _tentacle;
        [SerializeField] private PlayerUI.MovementReticle _movementReticle;
        [SerializeField] private GameObject _forceIndicatorPrefab;
        [SerializeField] private ControlPrompt _controlPrompt;

        /*
         * _inputReader is a reference to the script that determines the player inputs
         * _playerState is a reference to the script that determines the current player state
         * _environmentalPhysicsAffector is a reference to the EnvironmentalPhysicsAffector script
         * _forceIndicator refers to the sprite which points in the direction the player is applying forces on themself
         */
        private InputReader _inputReader;
        private PlayerState _playerState;
        private EnvironmentalPhysicsAffector _environmentalPhysicsAffector;
        private PlayerUI.ForceIndicator _forceIndicator;

        /*
         * _rb is a reference to the player's rigidbody component
         * _distanceJoint is a reference to the player's distance joint component, it allows for the swinging motion
         * _constant force is a reference to the players constant force component, it allows the player to have control over the motion
         */
        private Rigidbody2D _rb;
        private DistanceJoint2D _distanceJoint;
        private ConstantForce2D _constantForce;

        /*
         * _tentGrabSound is a reference to the grabbing sound
         * _tentShootSound is a reference to the shooting sound
         */
        [SerializeField] private EventReference _tentGrabSound, _tentShootSound;

        /*
         * _appliedForce is the amount of force added to the player each physics step
         */
        private Vector2 _appliedForce;

        private Transform _connectionPointCopy;

        private void Awake()
        {
            _playerState = GetComponent<PlayerState>();
            _environmentalPhysicsAffector = GetComponent<EnvironmentalPhysicsAffector>();

            _rb = GetComponent<Rigidbody2D>();
            _distanceJoint = GetComponent<DistanceJoint2D>();
            _constantForce =GetComponent<ConstantForce2D>();

            _connectionPointCopy = Instantiate(_connectionPoint);
        }

        private void Start()
        {
            _inputReader = InputReader.Instance;

            if (_inputReader == null)
            {
                Debug.LogError("There is not inputReader in the scene");
            }    
        }

        private void UpdateMovementReticle()
        {
            if (_playerState.SwingTentacleState == TentacleState.Free)
            {
                RaycastHit2D hit = new RaycastHit2D();
                if (FindSurfacePoint(ref hit))
                {
                    _movementReticle.SetPoint(hit.point, hit.normal, true);
                    return;
                }
            }

            _movementReticle.SetPoint(new Vector2(0.0f, 0.0f), new Vector2(0.0f, 0.0f), false);
        }

        private void ClearForceIndicator()
        {
            if (_forceIndicator != null)
            {
                Destroy(_forceIndicator.gameObject);
            }

            _forceIndicator = null;
        }

        private void CreateForceIndicator()
        {
            ClearForceIndicator();
            
            GameObject obj = Instantiate(_forceIndicatorPrefab);
            _forceIndicator = obj.GetComponent<PlayerUI.ForceIndicator>();
            if (_forceIndicator == null)
            {
                Debug.LogError("Force indicator created does not have a ForceIndicator script attached!");
                return;
            }
            _forceIndicator.RotatingCentre = transform;
        }

        private void Update()
        {
            if (_connectionPoint == null && (_playerState.SwingTentacleState == TentacleState.Connected || _playerState.SwingTentacleState == TentacleState.Awaiting))
            {
                DeactivateDistanceJoint();
            }
            
            UpdateMovementReticle();

            if (_inputReader.SwingShootPressed)
            {
                DetectSurface();
            }

            if (_playerState.Swinging)
            {
                if (!_inputReader.SwingShootPressed && !_inputReader.SwingShootHeld)
                {
                    DeactivateDistanceJoint();
                }

                if (_playerState.SwingTentacleState == TentacleState.Awaiting)
                {
                    bool connected = _tentacle.FireTentacle(transform.position, _connectionPoint.position);

                    if (connected)
                    {
                        _controlPrompt.RemoveLeftControls();
                        CreateForceIndicator();
                        //Play Sound
                        AudioManager.instance.PlayOneShot(_tentGrabSound, this.transform.position);
                        ActivateDistanceJoint();
                        _playerState.SwingTentacleState = TentacleState.Connected;
                    }
                }

                _appliedForce = Vector2.zero;

                if (_playerState.SwingTentacleState == TentacleState.Connected)
                {
                    _tentacle.DrawHook(transform.position, _connectionPoint.position);
                    UpdateAnchor();
                    UpdateSwingForce();
                    UpdateLength();

                    if (_appliedForce.magnitude > 0.0f)
                    {
                        _environmentalPhysicsAffector.Detach();
                    }

                    _forceIndicator.UpdatePosition(_inputReader.SwingAimDirection);
                }

                _constantForce.force = _appliedForce;
            }    
        }

        private void FixedUpdate()
        {
            if (_rb.velocity.magnitude > _statManager.SpeedCap)
            {
                _rb.velocity = _rb.velocity.normalized * _statManager.SpeedCap;
            }
        }

        /*
         * This script initialises the distanceJoint and enables it
         */
        private void ActivateDistanceJoint()
        {
            UpdateDistanceJointAnchor();
            _distanceJoint.distance = Vector2.Distance(transform.position, _connectionPoint.position);
            _distanceJoint.enabled = true;
        }
        
        /*
         * This script resets the distance joint and releases the player, disabling the distanceJoint
         */
        public void DeactivateDistanceJoint()
        {
            Debug.Log("called");
            Release();

            _playerState.Swinging = false;

            _playerState.SwingTentacleState = TentacleState.Free;

            _distanceJoint.enabled = false;
            _tentacle.ToggleRenderer(false);

            _constantForce.force = Vector2.zero;

            ClearForceIndicator();
        }

        /*
         * This function updates the distance joint to connect to connection point's current position
         */
        private void UpdateDistanceJointAnchor()
        {
            _distanceJoint.connectedAnchor = _connectionPoint.position;
        }

        /*
         * Modifies the connectionPoints position
         */
        private void UpdateConnectionPoint(Vector2 pos)
        {
            _connectionPoint.position = pos;
        }

        /*
         * Sends a raycast to find a connectable surface
         * Returns true if a valid surface was found within range
         * Returns RaycastHit2D through hit ref argument
         */
        private bool FindSurfacePoint(ref RaycastHit2D hit)
        {
            hit = Physics2D.Raycast(
                transform.position,
                _inputReader.SwingAimDirection.normalized,
                _statManager.MaximumSwingReach,
                _statManager.DetectableSwingLayers
            );

            if (hit.collider == null)
                return false;

            if (!UnityExtensions.IsInLayerMask(_statManager.ValidSwingConnectionLayers, hit.collider.gameObject.layer))
                return false;

            return true;
        }

        /*
         * Shoots a raycast based on the detectable layers
         * upon a hit in the valid connection layers, a tentacle is fired
         */
        private void DetectSurface()
        {
            if (_connectionPoint == null)
            {
                _connectionPoint = Instantiate(_connectionPointCopy);
            }

            RaycastHit2D hit = new RaycastHit2D();
            if (FindSurfacePoint(ref hit))
            {
                UpdateConnectionPoint(hit.point);
                _connectionPoint.parent = hit.collider.transform;
                _playerState.Swinging = true;
                _playerState.SwingTentacleState = TentacleState.Awaiting;
                _tentacle.ToggleRenderer(true);
                //Play Sound
                AudioManager.instance.PlayOneShot(_tentShootSound, this.transform.position);
            }
        }

        /*
         * This method is called when we want to change the distance joint's connected anchor
         * This allows the joint to move with moving platforms
         */
        private void UpdateAnchor()
        {
            _distanceJoint.connectedAnchor = _connectionPoint.transform.position;
        }

        /*
        * This method adds forces to the player on the horizontal axis
        * This allows the player to build momentum and swing
        */
        private void UpdateSwingForce()
        {
            float inputDirection = MenuState.InvertForces ? -1 : 1;
            float forceScaler = Mathf.Clamp(_inputReader.SwingForceDirection.x, -1, 1);
            _appliedForce.x += inputDirection * forceScaler * _statManager.MaximumSwingForce * _statManager.PlayerMass;
        }

        /*
         * This method is used to shorten or extend the tentacles length
         */
        private void UpdateLength()
        {
            if (_inputReader.SwingForceDirection.magnitude < 0.05f)
            {
                //We are not above the minimum input threshold
                return;
            }

            float forceScaler = Mathf.Abs(Mathf.Clamp(_inputReader.SwingForceDirection.y, -1, 1));

            Vector2 axisVector = MenuState.ParallelRetraction ? _connectionPoint.transform.position - transform.position : Vector2.up;

            float angle = Vector2.Angle(_inputReader.SwingForceDirection, axisVector);

            if (angle > _statManager.ExtensionRetractionZone / 2 && angle < (180 - (_statManager.ExtensionRetractionZone/2)))
            {
                return;
            }

            if (angle < _statManager.ExtensionRetractionZone / 2)
            {
                float minDist = _distanceJoint.distance;
                Vector2 dir = (_connectionPoint.position - transform.position).normalized;
                _appliedForce += Vector2.Dot(dir, Vector2.up) * Vector2.up * Physics2D.gravity.magnitude * _statManager.PlayerMass * _rb.gravityScale;
                _appliedForce += dir * forceScaler * _statManager.PlayerMass * _statManager.ExtensionRetractionSpeed;

                _distanceJoint.distance = Mathf.Clamp(Vector2.Distance(transform.TransformPoint(_distanceJoint.anchor), _connectionPoint.position), 0, minDist);
            }
            else
            {
                _distanceJoint.distance += forceScaler * _statManager.ExtensionRetractionSpeed * Time.deltaTime;
            }
        }

        /*
         * This class is used to launch the player when they release the tentacle
         */
        private void Release()
        {
            if (_playerState.Swinging && !_inputReader.SwingShootHeld && _playerState.SwingTentacleState == TentacleState.Connected)
            {
                float invert = MenuState.InvertLaunch ? -1 : 1;

                float forceScaler = Mathf.Clamp(_inputReader.SwingForceDirection.magnitude, 0, 1);

                _rb.AddForce(invert *  _inputReader.SwingForceDirection * _statManager.LaunchForce * forceScaler * _statManager.PlayerMass, ForceMode2D.Impulse);
            }
        }
    }
}
