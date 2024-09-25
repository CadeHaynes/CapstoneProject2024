using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using FMODUnity;

namespace Player
{
    public class HookController : MonoBehaviour
    {
        [SerializeField] private LayerMask _validConnectionLayers;
        [SerializeField] private LayerMask _detectableLayers;

        [SerializeField] private Transform _connectionPoint;

        [SerializeField] private HookDrawer _drawer;
        [SerializeField] private PlayerStatManager _stats;
        [SerializeField] private CrosshairController _crosshairController;

        [SerializeField] private float _maximumDistance;
        [SerializeField] private float _maximumSwingForce;
        [SerializeField] private float _extensionRetractionZone;
        [SerializeField] private float _extensionRetractionSpeed;
        [SerializeField] private float _perpendicularLaunchForce;
        [SerializeField] private float _parallelLaunchForce;

        private InputReader _inputReader;
        private StateManager _playerState;
        private ForceCalculator _forceCalculator;
        private Health.EnvironmentalPhysicsAffector _playerEnvironmentalPhysicsAffector;

        private Rigidbody2D _rb;
        private DistanceJoint2D _distanceJoint;
        private ConstantForce2D _constantForce;

        private Vector2 _appliedForce;

        //Fmod sounds
        [SerializeField] private EventReference tentGrabSound, tentShootSound;


        private void Awake()
        {
            _inputReader = GetComponent<InputReader>();
            _playerState = GetComponent<StateManager>();
            _forceCalculator = GetComponent<ForceCalculator>();
            _playerEnvironmentalPhysicsAffector = GetComponent<Health.EnvironmentalPhysicsAffector>();

            _rb = GetComponent<Rigidbody2D>();
            _distanceJoint = GetComponent<DistanceJoint2D>();
            _constantForce = GetComponent<ConstantForce2D>();

            _validConnectionLayers = _stats.ValidSwingingLayers;
            _detectableLayers = _stats.SwingingDetectableLayers;

            _maximumDistance = _stats.MaximumDistance;
            _maximumSwingForce = _stats.MaximumSwingForce;
            _extensionRetractionZone = _stats.ExtensionRetractionZone;
            _extensionRetractionSpeed = _stats.ExtensionRetractionSpeed;
            _perpendicularLaunchForce = _stats.PerpendicularLaunchForce;
            _parallelLaunchForce = _stats.ParallelLaunchForce;
        }

        private void Update()
        {
            if (_inputReader.InputData.SwingShootPressed)
            {
                DetectSurface();
            }

            if (_playerState.Swinging)
            {
                if (!_inputReader.InputData.SwingShootPressed && !_inputReader.InputData.SwingShootHeld)
                {
                    DeactivateHook();
                }

                if (_playerState.AwaitingSwingConnection)
                {
                    _playerState.SwingConnected = _drawer.FireHook(transform.position, _connectionPoint.position);

                    if (_playerState.SwingConnected)
                    {
                        //Play Sound
                        AudioManager.instance.PlayOneShot(tentGrabSound, this.transform.position);
                        ActivateHook();
                        _playerState.AwaitingSwingConnection = false;
                    }
                }

                _appliedForce = Vector2.zero;

                if (_playerState.SwingConnected)
                {
                    _drawer.DrawHook(transform.position, _connectionPoint.position);
                    UpdateAnchor();
                    UpdateSwingForce();
                    UpdateLength();

                    if (_appliedForce.magnitude > 0.0f)
                    {
                        _playerEnvironmentalPhysicsAffector.Detach();
                    }
                }

                _constantForce.force = _appliedForce;
            }
        }

        private void ActivateHook()
        {
            UpdateAnchor();
            _distanceJoint.distance = Vector2.Distance(transform.position, _connectionPoint.position);
            _distanceJoint.enabled = true;
        }

        private void DeactivateHook()
        {
            Release();

            _playerState.Swinging = false;

            _playerState.SwingConnected = false;
            _playerState.AwaitingSwingConnection = false;

            _distanceJoint.enabled = false;
            _drawer.ToggleRenderer(false);
        }

        private void UpdateConnectionPoint(Vector2 position)
        {
            _connectionPoint.position = position;
        }

        private void DetectSurface()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, _crosshairController.AimDirection, _maximumDistance, _detectableLayers);

            if (hit.collider != null && UnityExtensions.IsInLayerMask(_validConnectionLayers, hit.collider.gameObject.layer))
            {
                UpdateConnectionPoint(hit.point);
                _connectionPoint.parent = hit.collider.transform;
                _playerState.Swinging = true;
                _playerState.AwaitingSwingConnection = true;
                _drawer.ToggleRenderer(true);
                //Play Sound
                AudioManager.instance.PlayOneShot(tentShootSound, this.transform.position);
            }
        }

        private void UpdateAnchor()
        {
            _distanceJoint.connectedAnchor = _connectionPoint.transform.position;
        }

        private void UpdateSwingForce()
        {
            float invert = MenuState.InvertForces ? -1 : 1;
            _appliedForce.x += invert * _forceCalculator.HorizontalForceSclaer * _maximumSwingForce * _forceCalculator.PlayerMass;
        }

        private void UpdateLength()
        {
            if (_inputReader.InputData.SwingForce.magnitude < 0.05f)
            {
                return;
            }

            float verticalScaler = Mathf.Abs(_forceCalculator.VerticalForceScaler);

            Vector2 axisVector = MenuState.ParallelRetraction ? _connectionPoint.transform.position - transform.position : Vector2.up;

            float angle = Vector2.Angle(_inputReader.InputData.SwingForce, axisVector);

            if (angle > _extensionRetractionZone/2 && angle < (180 - _extensionRetractionZone))
            {
                return;
            }

            if (angle < _extensionRetractionZone / 2)
            {
                float minDist = _distanceJoint.distance;
                Vector2 dir = (_connectionPoint.position - transform.position).normalized;
                _appliedForce += dir * Physics2D.gravity.magnitude * _forceCalculator.PlayerMass * _rb.gravityScale;
                _appliedForce += dir * verticalScaler * _forceCalculator.PlayerMass * _extensionRetractionSpeed;

                _distanceJoint.distance = Mathf.Clamp(Vector2.Distance(transform.position, _connectionPoint.position), 0, minDist);
            }
            else
            {
                _distanceJoint.distance += verticalScaler * _extensionRetractionSpeed * Time.deltaTime;
            }
        }

        private void Release()
        {
            if (_playerState.SwingConnected && !_inputReader.InputData.SwingShootHeld)
            {
                Vector2 direction = (_distanceJoint.connectedAnchor - (Vector2)transform.position).normalized;

                Vector2 parallelComponent = (Vector2.Dot(_inputReader.InputData.SwingForce, direction) / Vector2.SqrMagnitude(direction)) * direction;
                Vector2 perpendicularComponent = _inputReader.InputData.SwingForce - parallelComponent;

                if (Vector2.Angle(parallelComponent, direction) > 45)
                {
                    parallelComponent = Vector2.zero;
                }

                float invert = MenuState.InvertLaunch ? -1 : 1;

                _rb.AddForce(invert * (parallelComponent * _parallelLaunchForce + perpendicularComponent * _perpendicularLaunchForce) * _forceCalculator.AppliedForceScaler * _forceCalculator.PlayerMass, ForceMode2D.Impulse);
            }
        }

        public void SetNewConnectionPoint(Transform connectionPoint)
        {
            _connectionPoint = connectionPoint;
        }
    }
}
