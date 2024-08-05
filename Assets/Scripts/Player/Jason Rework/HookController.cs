using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Player
{
    public class HookController : MonoBehaviour
    {
        /*
         * This class will control the grappling hook mechanic.
         * 
         */

        [SerializeField] private LayerMask _validConnectionLayers;

        [SerializeField] private float _maximumDistance;
        [SerializeField] private float _maximumForce;
        [SerializeField] private float _parallelLaunchForce;
        [SerializeField] private float _perpendicularLaunchForce;
        [SerializeField] private float _extensionRetractionSpeed;
        [SerializeField] private float _extensionRetractionZone;

        [SerializeField] private float _crosshairDistance;

        [SerializeField] private Transform _connectionPoint;
        [SerializeField] private Transform _crosshair;

        [SerializeField] private ForceCalculator _forceCalculator;
        [SerializeField] private HookDrawer _hookDrawer;

        private InputReader _inputReader;

        private Rigidbody2D _rb;
        private DistanceJoint2D _distanceJoint;
        private ConstantForce2D _constantForce;

        private bool _connected;
        private bool _awaitingConnection;

        private Vector2 _aimDirection;
        private Vector2 _appliedForce;

        private void Awake()
        {
            _inputReader = GetComponent<InputReader>();
            _rb = GetComponent<Rigidbody2D>();
            _distanceJoint = GetComponent<DistanceJoint2D>();
            _constantForce = GetComponent<ConstantForce2D>();
        }

        private void Update()
        {
            GetAimDirection();
            UpdateCursorPosition();

            if (_inputReader.InputData.ShootPressed)
            {
                AimedAtValidSurface();
            }

            if (!_inputReader.InputData.ShootPressed && !_inputReader.InputData.ShootHeld)
            {
                DeactivateHook();
            }

            if (_awaitingConnection)
            {
                _connected = _hookDrawer.FireHook(_connectionPoint.position);

                if (_connected)
                {
                    ActivateHook();
                    _awaitingConnection = false;
                }
            }

            _appliedForce = Vector2.zero;

            if (_connected)
            {
                _hookDrawer.DrawHook(transform.position, _connectionPoint.position);
                UpdateAnchor();
                UpdateSwingForce();
                UpdateDistanceJoint();
            }

            _constantForce.force = _appliedForce;
        }

        private void OnDisable()
        {
            DeactivateHook();
        }

        /*
         * This method takes the mouse position from the user inputs and calculates the aim direction vector from the current position.
         */
        private void GetAimDirection()
        {
            _aimDirection = _inputReader.InputData.Aim.normalized;
        }

        private void UpdateCursorPosition()
        {
            if (_awaitingConnection)
            {
                _crosshair.gameObject.SetActive(false);
            }
            else if (!_connected)
            {
                _crosshair.gameObject.SetActive(true);
            }
            _crosshair.position = (Vector2)transform.position + _aimDirection * _crosshairDistance;
        }

        /*
         * This method updates the position of the connection point.
         */
        private void UpdateConnectionPoint(Vector2 position)
        { 
            _connectionPoint.position = position;
        }

        /*
         * This method determines whether or not the player has aimed at a valid object.
         * If they have it will move the connection point to the position on the hit object.
         */
        private void AimedAtValidSurface()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, _aimDirection, _maximumDistance, _validConnectionLayers);

            if (hit.collider != null)
            {
                UpdateConnectionPoint(hit.point);
                _connectionPoint.parent = hit.collider.transform;
                _awaitingConnection = true;
                _hookDrawer.ToggleRenderer(true);
                _forceCalculator.gameObject.SetActive(true);
            }
        }

        /*
         * Called to set the distance join to active and update the distance.
         */
        private void ActivateHook()
        {
            _distanceJoint.distance = Vector2.Distance(transform.position, _connectionPoint.position);
            _distanceJoint.enabled = true;
        }

        private void DeactivateHook()
        {
            Release();
            _distanceJoint.enabled = false;
            _forceCalculator.gameObject.SetActive(false);
            _hookDrawer.ToggleRenderer(false);

            _connected = false;
            _awaitingConnection = false;
        }
        
        /*
         * This method is called to move the connected anchor to the new connection point position.
         */
        private void UpdateAnchor()
        {
            _distanceJoint.connectedAnchor = _connectionPoint.position;
        }

        private void UpdateSwingForce()
        {
            if (_inputReader.InputData.ShootHeld && _connected)
            {
                _appliedForce += new Vector2(_maximumForce * -_forceCalculator.AppliedHorizontalForceScaler, 0);
            }
        }

        private void UpdateDistanceJoint()
        {
            float verticalForceScaler = Mathf.Abs(_forceCalculator.AppliedVerticalForceScaler);

            float angle = Vector2.Angle(_forceCalculator.AppliedForceDirection, _forceCalculator.transform.up);

            if (angle > _extensionRetractionZone/2 && angle < (180 - _extensionRetractionZone/2))
            {
                verticalForceScaler = 0;
            }

            if (_inputReader.InputData.ShootHeld && _connected)
            {
                if (angle < _extensionRetractionZone / 2)
                {
                    float minDist = _distanceJoint.distance;
                    Vector2 dir = (_connectionPoint.position - transform.position).normalized;
                    _appliedForce += dir * 4 * _rb.mass * 16 * 9.8f * verticalForceScaler;
                    _distanceJoint.distance = Mathf.Clamp(Vector2.Distance(transform.position, _connectionPoint.transform.position), 0, minDist);
                }
                else
                {
                    _distanceJoint.distance += _extensionRetractionSpeed * verticalForceScaler * Time.deltaTime;
                }
            }
        }

        private void Release()
        {
            if (_connected && !_inputReader.InputData.ShootHeld)
            {
                Vector2 directionToConnection = (_distanceJoint.connectedAnchor - (Vector2)transform.position).normalized;

                Vector2 parallelComponent = (Vector2.Dot(_forceCalculator.AppliedForceDirection, directionToConnection) / Vector2.SqrMagnitude(directionToConnection)) * directionToConnection;

                Vector2 perpendicularComponent = _forceCalculator.AppliedForceDirection - parallelComponent;

                if (Vector2.Angle(parallelComponent, directionToConnection) > 45)
                {
                    parallelComponent = Vector2.zero;
                }

                _rb.AddForce((parallelComponent * _parallelLaunchForce + perpendicularComponent * _perpendicularLaunchForce) * _forceCalculator.AppliedForceScaler, ForceMode2D.Impulse);
            }
        }
    }
}
