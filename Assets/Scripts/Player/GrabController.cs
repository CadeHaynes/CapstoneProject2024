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
         */
        [SerializeField] private StatManager _statManager;
        [SerializeField] private Transform _connectionPoint;
        [SerializeField] private TentacleDrawer _tentacle;
        [SerializeField] private PlayerUI.ObjectReticle _objectReticle;
        [SerializeField] private GameObject _forceIndicatorPrefab;
        [SerializeField] private Material _highlightMaterial;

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

        private void Awake()
        {
            _playerState = GetComponent<PlayerState>();

            _rb = GetComponent<Rigidbody2D>();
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
            if (_playerState.GrabTentacleState == TentacleState.Free)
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

        /*
         * Sends a raycast to find a grabbable object
         * Returns true if a valid object was found
         * Returns RaycastHit2D through hit ref argument
         */
        private bool FindObjectToGrab(ref RaycastHit2D hit)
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
        }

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
        private void DeactivateHook()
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