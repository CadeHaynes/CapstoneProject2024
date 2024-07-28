using System.Collections;
using System.Collections.Generic;
using Tentacle;
using UnityEngine;
using UnityEngine.InputSystem;

public class ForceCalculator : MonoBehaviour
{
    [SerializeField] private float _maximumForceDistance;

    [SerializeField] private float _cursorSpeed;

    [SerializeField] private Rigidbody2D _cursorRB;

    [SerializeField] private InputReader _inputReader;

    [SerializeField] private float _rateOfChange;

    private DistanceJoint2D _distanceJoint;

    private Vector2 _direction;
    private Vector2 _directionToCenter;

    private float _retractionSpeed;
    private bool _slowDown;

    private Vector2 _appliedForceDirection;
    private float _appliedForceScaler;
    private float _appliedHorizontalForceScaler;
    private float _appliedVerticalForceScaler;

    private void Awake()
    {
        transform.SetParent(Camera.main.transform);
        transform.localScale = Vector3.one * _maximumForceDistance + new Vector3(2,2,2);
        _distanceJoint = _cursorRB.gameObject.GetComponent<DistanceJoint2D>();
        _distanceJoint.distance = _maximumForceDistance;
    }

    private void OnEnable()
    {
        transform.position = _inputReader.InputData.Aim;
        _cursorRB.transform.localPosition = Vector3.zero;
        _distanceJoint.connectedAnchor = transform.position;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        Vector2 mouseEndPos = Camera.main.WorldToScreenPoint(transform.position);
        Cursor.lockState = CursorLockMode.None;
        Mouse.current.WarpCursorPosition(mouseEndPos);
        Cursor.visible = true;
    }

    private void Update()
    {
        GetDirection();
        SetCursorSpeed();

        CalculateForces();

        _distanceJoint.connectedAnchor = transform.position;
    }

    private void GetDirection()
    {
        _direction = _inputReader.InputData.MouseDelta.normalized;
        _directionToCenter = (Vector2.zero - (Vector2)_cursorRB.transform.localPosition);
    }

    private void SetCursorSpeed()
    {
        if (_direction.magnitude > 0.05f)
        {
            _cursorRB.velocity = Vector2.Lerp(_cursorRB.velocity, _direction * _cursorSpeed, _rateOfChange * Time.deltaTime);
            _retractionSpeed = 0;
        }
        else if (_retractionSpeed == 0)
        {
            _cursorRB.velocity = Vector2.Lerp(_cursorRB.velocity, Vector2.zero, _rateOfChange * Time.deltaTime);
            if (_cursorRB.velocity.magnitude < 0.5f)
            {
                _retractionSpeed = _cursorRB.velocity.magnitude;
            }
        }
        else
        {
            _retractionSpeed = Mathf.Lerp(_retractionSpeed, _cursorSpeed, _rateOfChange * Time.deltaTime);
            _cursorRB.velocity = _directionToCenter * _retractionSpeed;
        }
    }

    private Vector2 CalculateForceDirection()
    {
        Vector2 direction = (transform.position - _cursorRB.transform.position).normalized;
        return direction;
    }

    private float CalculateAppliedForceScale()
    {
        float distance = Vector2.Distance(transform.position, _cursorRB.transform.position) / _maximumForceDistance;
        return Mathf.Clamp(distance, 0, 1);
    }

    private float CalculateHorizontalForceScale()
    {
        float horizontalFraction = (_cursorRB.transform.position.x - transform.position.x) / _maximumForceDistance;
        return Mathf.Clamp(horizontalFraction, -1, 1);
    }

    private float CalculateVerticalForceScale()
    {
        float verticalForceFraction = (_cursorRB.transform.position.y - transform.position.y) / _maximumForceDistance;
        return  Mathf.Clamp(verticalForceFraction, -1, 1);
    }

    private void CalculateForces()
    {
        _appliedForceDirection = CalculateForceDirection();
        _appliedForceScaler = CalculateAppliedForceScale();
        _appliedHorizontalForceScaler = CalculateHorizontalForceScale();
        _appliedVerticalForceScaler = CalculateVerticalForceScale();
    }

    public Vector2 AppliedForceDirection { get { return _appliedForceDirection; } }
    public float AppliedForceScaler { get { return _appliedForceScaler; } }
    public float AppliedHorizontalForceScaler { get { return _appliedHorizontalForceScaler; } }
    public float AppliedVerticalForceScaler { get { return _appliedVerticalForceScaler; } }
}
