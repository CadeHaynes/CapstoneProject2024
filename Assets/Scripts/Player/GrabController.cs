using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Health;
using Enemy;
using FMODUnity;
using Unity.VisualScripting;

namespace Player
{
    public class GrabController : MonoBehaviour
    {
        /*
         * This class will handle the behaviour when the player wants to grab an object
         * It will move objects
         * It will throw objects and it will calcualte the relative forces to be applied
         */

        /*
         * _statManager is a reference to the player's stats
         * _connectionPoint is used to determine where to grab onto objects
         * _tentacle is a used to draw the tentacle from the player to the end point
         * _objectReticle is a reference to the reticle which indicates where the player is aiming their object tenticle towards
         * _forceIndicatorPrefab is instantiated when an object is grabbed, to point an arrow from a grabbed object in the direction the player is aiming
         * _highlightMaterial is the material to use on highlighted objects when pointing the object reticle
         * _controlPrompt is used to disable the swing controls (left stick and left trigger) when the player first successfully swings
         */
        [SerializeField] private StatManager _statManager;
        [SerializeField] private Transform _connectionPoint;
        [SerializeField] private TentacleDrawer _tentacle;
        [SerializeField] private PlayerUI.ObjectReticle _objectReticle;
        [SerializeField] private GameObject _forceIndicatorPrefab;
        [SerializeField] private Material _highlightMaterial;
        [SerializeField] private ControlPrompt _controlPrompt;

        /*
         * _inputReader is a reference to the player's inputs
         * _playerState is a reference to determines the player's current state
         */
        private InputReader _inputReader;
        private PlayerState _playerState;

        /*
         * _rb is the player's rigidbody
         */
        private Rigidbody2D _rb;

        //Fmod sounds
        [SerializeField] private EventReference _tentGrabSound, _tentShootSound;

        /*
         * _connectedMass determines the mass of a grabbed object
         * _connectedObject is a reference to the grabbed object
         * _forceIndicator refers to the sprite which points in the aim direction, centred around the currently held object
         * _highlightedObject is the object currently highlighted
         * _originalMaterial is the material of _highlightedObject before it was highlighted
         */
        private float _connectedMass;
        private GameObject _connectedObject;
        private Rigidbody2D _connectedRB;
        private ConstantForce2D _connectedCF;
        private PlayerUI.ForceIndicator _forceIndicator;
        private GameObject _highlightedObject;
        private Material _originalMaterial;

        private Transform _connectionPointCopy;

        //private Vector2 _grabAimMinDirection;
        //private Vector2 _grabAimMaxDirection;
        private Vector2[] _grabAimDirections;

        private void Awake()
        {
            _playerState = GetComponent<PlayerState>();

            _rb = GetComponent<Rigidbody2D>();
            _connectionPointCopy = Instantiate(_connectionPoint);

            //CalculateGrabAimBoundRotations();
        }

        private void Start()
        {
            _inputReader = InputReader.Instance;

            if (_inputReader == null)
            {
                Debug.LogError("There is not inputReader in the scene");
            }

            CalculateGrabAimRayRotations();
        }

        private void ClearHighlightedObject()
        {
            if (_highlightedObject != null)
            {
                _highlightedObject.GetComponent<Renderer>().material = _originalMaterial;
                _originalMaterial = null;
                _highlightedObject = null;
            }
        }

        private void HighlightObject(GameObject obj)
        {
            ClearHighlightedObject();
            
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                _highlightedObject = obj;
                _originalMaterial = renderer.material;
                renderer.material = _highlightMaterial;
            }
        }

        private void UpdateObjectReticle()
        {
            if (_playerState.GrabTentacleState == TentacleState.Free && _inputReader.GrabAimDirection.sqrMagnitude > 0.0f)
            {
                RaycastHit2D hit = new RaycastHit2D();
                if (FindObjectToGrab(ref hit))
                {
                    // Object is targeted
                    _objectReticle.SetAppearance(_inputReader.GrabAimDirection, true, hit.distance);
                    HighlightObject(hit.transform.gameObject);
                }
                else
                {
                    // No objects in sight
                    _objectReticle.SetAppearance(_inputReader.GrabAimDirection, false, hit.distance);
                    ClearHighlightedObject();
                }
            }
            else
            {
                _objectReticle.SetAppearance(new Vector2(0.0f, 0.0f), false, 0.0f);
                ClearHighlightedObject();
            }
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
            _forceIndicator.RotatingCentre = _connectedObject.transform;
        }

        private void Update()
        {
            if (_connectionPoint == null && (_playerState.GrabTentacleState == TentacleState.Connected || _playerState.GrabTentacleState == TentacleState.Awaiting))
            {
                DeactivateHook();
            }

            if (_inputReader.GrabShootPressed && _playerState.GrabTentacleState != TentacleState.Connected)
            {
                DetectSurface();
            }

            UpdateObjectReticle();

            if (_playerState.Grabbing)
            {
                if (MenuState.ToggleGrab)
                {
                    if (_inputReader.GrabShootPressed && _playerState.GrabTentacleState == TentacleState.Connected)
                    {
                        DeactivateHook();
                    }
                }
                else if (!_inputReader.GrabShootPressed && !_inputReader.GrabShootHeld && _playerState.GrabTentacleState != TentacleState.Free)
                {
                    DeactivateHook();
                }

                if (_playerState.GrabTentacleState == TentacleState.Awaiting)
                {
                    bool connected = _tentacle.FireTentacle(transform.position, _connectionPoint.position);

                    if (connected)
                    {
                        _controlPrompt.RemoveRightControls();
                        _playerState.GrabTentacleState = TentacleState.Connected;
                        CreateForceIndicator();
                        //Play Sound
                        AudioManager.instance.PlayOneShot(_tentGrabSound, this.transform.position);
                    }
                }

                if (_playerState.GrabTentacleState == TentacleState.Connected)
                {
                    _tentacle.DrawHook(transform.position, _connectionPoint.position);
                    ApplyMovementForce();
                    ManageHeldGun();
                    _forceIndicator.UpdatePosition(_inputReader.GrabAimDirection);

                    if (Vector2.Distance(transform.position, _connectedObject.transform.position) > _statManager.BreakDistance)
                    {
                        DeactivateHook();
                    }
                }
            }
        }

        /*
         * updates the position of the connectionPoint
         */
        private void UpdateConnectionPoint(Vector2 position)
        {
            _connectionPoint.position = position;
        }

        // Precalculates the rotation matrix values for the grab aiming raycast directions
        private void CalculateGrabAimRayRotations()
        {
            int n = _statManager.GrabConeRayCount;
            _grabAimDirections = new Vector2[n*2];

            for (int i = -n; i < n; i++)
            {
                _grabAimDirections[i+n] = new Vector2(
                    Mathf.Cos((float)i * _statManager.GrabConeAngleRange * Mathf.Deg2Rad),
                    Mathf.Sin((float)i * _statManager.GrabConeAngleRange * Mathf.Deg2Rad)
                );
            }
        }

        // Precalculates the rotation matrix values for the grab aiming bounding cone
        /*private void CalculateGrabAimBoundRotations()
        {
            _grabAimMaxDirection = new Vector2(
                Mathf.Cos(_statManager.GrabConeAngleRange * Mathf.Deg2Rad),
                Mathf.Sin(_statManager.GrabConeAngleRange * Mathf.Deg2Rad)
            );
            _grabAimMinDirection = new Vector2(
                Mathf.Cos(-1.0f * _statManager.GrabConeAngleRange * Mathf.Deg2Rad),
                Mathf.Sin(-1.0f * _statManager.GrabConeAngleRange * Mathf.Deg2Rad)
            );
        }*/

        /*private bool DirectionWithinRange(Vector2 angle, Vector2 a, Vector2 c)
        {
            // https://stackoverflow.com/questions/13640931/how-to-determine-if-a-vector-is-between-two-other-vectors
            // if (AxB * AxC >= 0 && CxB * CxA >= 0)
            // AxB = Ay*Bx-Ax*By

            return (
                (a.y * angle.x - a.x * angle.y) * (a.y * c.x - a.x * c.y) >= 0 &&
                (c.y * angle.x - c.x * angle.y) * (c.y * a.x - c.x * a.y) >= 0
            );
        }*/

        private Vector2 RotateVector2(Vector2 dir, Vector2 rotation)
        {
            // Rotated vector = x(cos(theta), sin(theta)) + y(-sin(theta), cos(theta))

            Vector2 a = dir.x * new Vector2(rotation.x, rotation.y);
            Vector2 b = dir.y * new Vector2(-rotation.y, rotation.x);
            return a + b;
        }

        /*
         * Sends multiple raycasts to find a grabbable object
         * Returns true if a valid object was found
         * Returns RaycastHit2D through hit ref argument
         */
        private bool FindObjectToGrab(ref RaycastHit2D hit)
        {
            bool foundValidObject = false;
            RaycastHit2D[] hits = new RaycastHit2D[_grabAimDirections.Length];

            for (int i = 0; i < hits.Length; i++)
            {
                Vector2 direction = RotateVector2(_inputReader.GrabAimDirection, _grabAimDirections[i]);
                hits[i] = Physics2D.Raycast(
                    transform.position,
                    direction,
                    _statManager.MaximumGrabReach,
                    _statManager.DetectableGrabLayers
                );

                //Debug.DrawLine(transform.position, (Vector2)transform.position + direction, Color.red);

                if (hits[i].collider == null)
                    continue;

                if (!UnityExtensions.IsInLayerMask(_statManager.ValidGrabConnectionLayers, hits[i].collider.gameObject.layer))
                    continue;

                //Debug.DrawLine(transform.position, hits[i].point, Color.green);

                if (hit.collider == null || hits[i].distance < hit.distance)
                    hit = hits[i];

                foundValidObject = true;
            }

            return foundValidObject;
        }

        /*
         * Uses a circlecast to find an object
         * Returns true if a valid object was found
         * Returns RaycastHit2D through hit ref argument
         */
        /*private bool FindObjectToGrabWithCirclecast(ref RaycastHit2D hit)
        {
            Vector2 origin = transform.position;
            ContactFilter2D filter = new ContactFilter2D();
            filter.layerMask = _statManager.ValidGrabConnectionLayers;
            
            List<RaycastHit2D> hits = new List<RaycastHit2D>();
            int hitCount = Physics2D.CircleCast(
                origin,
                _statManager.MaximumGrabReach,
                new Vector2(0.0f, 0.0f),
                filter,
                hits,
                0.0f
            );

            if (hitCount <= 0)
                return false;

            // Calculate directions to bound the cone
            Vector2 minDirection = RotateVector2(_inputReader.GrabAimDirection, _grabAimMinDirection);
            Vector2 maxDirection = RotateVector2(_inputReader.GrabAimDirection, _grabAimMaxDirection);

            Debug.DrawLine(origin, origin + minDirection);
            Debug.DrawLine(origin, origin + maxDirection);

            bool foundValidObject = false;
            for (int i = 0; i < hitCount; i++)
            {
                // Filter out ones not within angle bounds
                Vector2 direction = hits[i].point - origin;
                if (DirectionWithinRange(direction, minDirection, maxDirection))
                {
                    // Check that nothing is blocking it by testing with a raycast
                    RaycastHit2D rayHit = Physics2D.Raycast(
                        origin,
                        direction,
                        _statManager.MaximumGrabReach,
                        _statManager.DetectableGrabLayers
                    );
                    if (rayHit.collider != null && rayHit.transform.position == hits[i].transform.position)
                    {
                        Debug.Log("Found point in direction: " + direction + ", " + hits[i].transform.gameObject.name);
                        Debug.DrawLine(origin, rayHit.transform.position);
                        if (!foundValidObject || rayHit.distance < hit.distance)
                        {
                            hit = rayHit;
                            foundValidObject = true;
                        }
                    }
                }
            }

            return foundValidObject;
        }*/

        /*
         * Sends a raycast to find a grabbable object
         * Returns true if a valid object was found
         * Returns RaycastHit2D through hit ref argument
         */
        /*private bool FindObjectToGrabWithRaycast(ref RaycastHit2D hit)
        {
            hit = Physics2D.Raycast(
                transform.position,
                _inputReader.GrabAimDirection,
                _statManager.MaximumGrabReach,
                _statManager.DetectableGrabLayers
            );

            if (hit.collider == null)
                return false;

            if (!UnityExtensions.IsInLayerMask(_statManager.ValidGrabConnectionLayers, hit.collider.gameObject.layer))
                return false;

            return true;
        }*/

        /*
         * Shoots a raycast and returns a valid object
         * On successful hit, a hingejoint is active
         */
        private void DetectSurface()
        {
            RaycastHit2D hit = new RaycastHit2D();
            if (FindObjectToGrab(ref hit))
            {
                if (_connectionPoint == null)
                {
                    _connectionPoint = Instantiate(_connectionPointCopy);
                }

                UpdateConnectionPoint(hit.point);
                _connectionPoint.parent = hit.collider.transform;
                
                _connectedObject = hit.collider.gameObject;
                _connectedRB = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                _connectedCF = hit.collider.gameObject.GetComponent<ConstantForce2D>();

                if (_connectedCF  == null)
                {
                    _connectedCF = hit.collider.AddComponent<ConstantForce2D>();
                }

                _connectedMass = _connectedObject.tag == "Enemy" ? GetRagdollMass() : _connectedRB.mass;
                _connectedCF.force = Vector2.up * -Physics2D.gravity * _connectedRB.gravityScale * _connectedMass;
                
                _playerState.Grabbing = true;
                _playerState.GrabTentacleState = TentacleState.Awaiting;

                _connectedObject.layer = 21;

                _tentacle.ToggleRenderer(true);

                //Play Sound
                AudioManager.instance.PlayOneShot(_tentShootSound, this.transform.position);
            }
        }

        /*
         * Handles the release of the object
         * Launches the object and resets the player state and tentacle renderer
         */
        public void DeactivateHook()
        {
            if (_connectedObject != null)
            {
                _connectedCF.force = Vector2.zero;

                ResetLayer reset = _connectedObject.GetComponent<ResetLayer>();
                if (reset == null)
                {
                    reset = _connectedObject.AddComponent<ResetLayer>();
                }
                reset.ResetDefaultLayer();

                if (_playerState.GrabTentacleState == TentacleState.Connected)
                {
                    LaunchObject();
                }
            }

            _playerState.Grabbing = false;

            ClearForceIndicator();

            _playerState.GrabTentacleState = TentacleState.Free;

            _tentacle.ToggleRenderer(false);
        }

        /*
         * moves the connectionPoint around
         */
        private void ApplyMovementForce()
        {
            float massDifference = _playerState.Locked ? _statManager.LockedInStrength * _connectedMass : _statManager.PlayerMass - _connectedMass;

            float forceScaler = Mathf.Clamp(_inputReader.GrabForceDirection.magnitude, 0, 1);

            Vector2 velocity = forceScaler * _inputReader.GrabAimDirection * _statManager.MaximumGrabForce;

            if (_inputReader.GrabForceDirection.magnitude < 0.01f)
            {
                Vector2 slowDownVelocity = velocity;
                slowDownVelocity -= velocity.normalized * _statManager.SlowDownRate * Time.fixedDeltaTime;

                if (slowDownVelocity.magnitude > velocity.magnitude)
                {
                    velocity = Vector2.zero;
                    _connectedRB.velocity = Vector2.zero;
                }
                else
                {
                    velocity = slowDownVelocity;
                }
            }

            velocity += _rb.velocity;

            _connectedRB.velocity = velocity;

            _connectedMass = _connectedObject.tag == "Enemy" ? GetRagdollMass() : _connectedRB.mass;
            _connectedCF.force = Vector2.up * -Physics2D.gravity *  _connectedMass;
        }

        /*
         * Adds an impulse force the object and disconnects the hingejoint
         */
        private void LaunchObject()
        {
            _connectedMass = _connectedObject.tag == "Enemy" ? GetRagdollMass() : _connectedRB.mass;

            float forceScaler = Mathf.Clamp(_inputReader.GrabForceDirection.magnitude, 0, 1);

            Vector2 appliedForce = forceScaler * _inputReader.GrabAimDirection * _statManager.MaximumThrowForce * _connectedMass;

            _connectedRB.AddForce(appliedForce, ForceMode2D.Impulse);
        }

        private float GetRagdollMass()
        {
            RagdollMass mass = null;

            Transform parent = _connectedObject.transform;

            while (mass == null)
            {
                if (parent == null)
                {
                    return _connectedRB.mass;
                }

                mass = parent.GetComponent<RagdollMass>();
                parent = parent.parent;
            }

            return mass.CalculateMass();
        }

        /*
         * How the game handles if the player grabs a gun
         */
        private void ManageHeldGun()
        {
            var gunCheck = _connectedObject.GetComponent<GunFire>();

            if (gunCheck)
            {
                Vector2 pos = transform.position;
                Vector2 dir = (Vector2)_connectionPoint.position - pos;
                _connectedObject.transform.rotation = Quaternion.FromToRotation(Vector3.down, dir);
                gunCheck.AutoFire(pos); //As long as the player cannot pick up and fire grenades, the actual value of the parameter here doesn't matter
            }
        }
    }
}