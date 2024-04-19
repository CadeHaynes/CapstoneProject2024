using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PlayerMovement
{
    public class MovementHandler : MonoBehaviour
    {
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private GameObject _forceIndicator;
        [SerializeField] private GameObject _aimIndicator;

        [SerializeField] private LayerMask _hookableLayer;
        [SerializeField] private float _maxReach;

        [SerializeField] private float _maxForceDistance;
        [SerializeField] private float _maxAppliedForce;
        [SerializeField] private float _maxLaunchForce;

        private Rigidbody2D _rb;
        private DistanceJoint2D _joint;
        private ConstantForce2D _constForce;
        private LineRenderer _lineRenderer;

        private Vector2 _direction;
        private Vector2 _connectionPoint;

        private float _appliedForceFraction;
        private Vector2 _appliedForceDirection;

        private bool _validSurface;
        private bool _readyForLaunch;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _joint = GetComponent<DistanceJoint2D>();
            _constForce = GetComponent<ConstantForce2D>();
            _lineRenderer = GetComponent<LineRenderer>();
            _forceIndicator = GameObject.Find("ForceIndicator");
        }

        private void Update()
        {
            CalculateAim();
            CheckValidSurface();

            AttemptHookConnection();

            HandleForceIndicatorState();
            CalcualteAppliedForce();
            GetForceIndicatorDirection();
            ApplyConstantHoriztonalForce();
            AttemptLaunch();

            DrawLine();
        }

        private void CalculateAim()
        {
            _direction = transform.position;
            _direction = _inputReader.InputData.Aim - _direction;
            _direction.Normalize();
        }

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

        private void AttemptHookConnection()
        {
            if (_inputReader.InputData.ShootPressed && _validSurface)
            {
                _joint.connectedAnchor = _connectionPoint;
                _joint.maxDistanceOnly = true;
                _joint.distance = Vector2.Distance(transform.position, _connectionPoint);
                _readyForLaunch = true;
                _joint.enabled = true;
            }

            if (!_inputReader.InputData.ShootHold)
            {
                _joint.enabled = false;
            }
        }

        private void HandleForceIndicatorState()
        {
            if (_inputReader.InputData.ShootPressed)
            {
                _forceIndicator.transform.position = _inputReader.InputData.Aim;
                _forceIndicator.SetActive(true);
            }
            else if (!_inputReader.InputData.ShootHold)
            {
                _forceIndicator.SetActive(false);
            }
        }

        private void CalcualteAppliedForce()
        {
            _appliedForceFraction = Vector2.Distance(_forceIndicator.transform.position, _inputReader.InputData.Aim) / _maxForceDistance;
            _appliedForceFraction = Mathf.Clamp(_appliedForceFraction, 0, 1);
        }

        private void GetForceIndicatorDirection()
        {
            _appliedForceDirection = _forceIndicator.transform.position;
            _appliedForceDirection -= _inputReader.InputData.Aim;
            _appliedForceDirection.Normalize();
        }

        private void ApplyConstantHoriztonalForce()
        {
            if (_inputReader.InputData.ShootHold)
            {
                _constForce.force = new Vector2(_maxAppliedForce * _appliedForceFraction * Mathf.Sign(_appliedForceDirection.x), 0);
            }
            else
            {
                _constForce.force = Vector2.zero;
            }
        }

        private void AttemptLaunch()
        {
            if (_readyForLaunch && !_inputReader.InputData.ShootHold)
            {
                _rb.AddForce(_maxLaunchForce * _appliedForceFraction * _appliedForceDirection, ForceMode2D.Impulse);
                _readyForLaunch = false;
            }
        }

        private void DrawLine()
        {
            if (_inputReader.InputData.ShootHold)
            {
                _lineRenderer.enabled = true;

                Vector3[] positions = new Vector3[] { transform.TransformPoint(_joint.anchor), _joint.connectedAnchor };
                _lineRenderer.SetPositions(positions);
            }
            else
            {
                _lineRenderer.enabled = false;
            }
        }
    }
}