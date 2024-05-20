using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tentacle
{
    public class ForceIndicatorHandler : MonoBehaviour
    {
        [Header("Indicator Attributes")]
        /*
         * _movementSpeed refers to how fast the indicator chases the mouse
         * _deadzone refers to how close the indicator gets to the mouse position before it stops moving
         * _inputReader is a reference to the game object that reads the player's inputs.
         */
        [SerializeField] private float _movementSpeed;
        [SerializeField] private float _deadzone;
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private GameObject _eye;
        [SerializeField] private float _rateOfChange;

        /*
         * _rb is an external reference to a rigidbody.
         */
        private Rigidbody2D _rb;
        private DistanceJoint2D _distanceJoint;

        /*
         * _direction is a data variable that stores a 2D vector in the direction of the mouse's current position.
         */
        private Vector2 _moveDirection;
        private float _maxForceDistance;
        private float _time;
        private float _timeLastInput;
        private float _currentRetractionSpeed;

        /*
         * This method is called when the script is initialised.
         * 
         * This instantiates the external reference variables.
         */
        private void Awake()
        {
            _rb = _eye.GetComponent<Rigidbody2D>();
            _distanceJoint = _eye.GetComponent<DistanceJoint2D>();
            transform.parent = Camera.main.gameObject.transform;
            _time = 0;
        }

        private void OnEnable()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            _eye.transform.localPosition = Vector3.zero;
            _distanceJoint.connectedAnchor = Vector2.zero;
            _distanceJoint.distance = _maxForceDistance;
            _distanceJoint.maxDistanceOnly = true;
            _time = 0;
        }

        private void OnDisable()
        {
            Vector2 mouseEndPos = Camera.main.WorldToScreenPoint(transform.position);
            Cursor.lockState = CursorLockMode.None;
            Mouse.current.WarpCursorPosition(mouseEndPos);
            Cursor.visible = true;
        }

        /*
         * This method is called every frame.
         * It handles updating the direction and velocity of the indicator.
         */
        private void Update()
        {
            _time += Time.deltaTime;
            GetMovementDirection();
            ApplyVelocity();
        }

        public void SetForceInformation(float maxDistance)
        {
            _maxForceDistance = maxDistance;
            transform.localScale = Vector3.one * _maxForceDistance / 2.5f;

        }

        private void GetMovementDirection()
        {
            _moveDirection = (_inputReader.InputData.MouseDelta).normalized;
        }

        /*
         * Updates the velocity of the object to ensure it is always moving towards the mouse.
         * If the indicator is within deadzone range we do not want the object ot move.
         * Otherwise we calculate the velocity by multiplying the direction by the movement speed.
         */
        private void ApplyVelocity()
        {
            if (_moveDirection.magnitude > 0)
            {
                _rb.velocity = Vector2.Lerp(_rb.velocity, _moveDirection * _movementSpeed, _rateOfChange * Time.deltaTime);
                _timeLastInput = _time;
                _currentRetractionSpeed = 0;
            }
            else if(CalculateAppliedForceFraction() > _deadzone && (_time - _timeLastInput) > 0.05f)
            {
                _currentRetractionSpeed = Mathf.Lerp(_currentRetractionSpeed, _movementSpeed, 0.5f * Time.deltaTime);
                _rb.velocity = (transform.position - _eye.transform.position).normalized * _currentRetractionSpeed;
            }
            else if ((_time - _timeLastInput) > 0.05f)
            {
                _rb.velocity = Vector2.zero;
                _eye.transform.localPosition = Vector2.zero;
            }
        }

        public Vector2 CalculateForceDirection()
        {
            Vector2 appliedForceDirection = transform.position - _eye.transform.position;
            appliedForceDirection.Normalize();
            return appliedForceDirection;
        }

        public float CalculateAppliedForceFraction()
        {
            float appliedForceFraction = Vector2.Distance(_eye.transform.position, transform.position) / _maxForceDistance;
            appliedForceFraction = Mathf.Clamp(appliedForceFraction, 0, 1);
            return appliedForceFraction;
        }

        public float CalculateHorizontalForceFraction()
        {
            float horizontalForceFraction = (_eye.transform.position.x - transform.position.x) / _maxForceDistance;
            horizontalForceFraction = Mathf.Clamp(horizontalForceFraction, -1, 1);
            return -horizontalForceFraction;
        }

        public float CalculateVerticalForceFraction()
        {
            float verticalForceFraction = (_eye.transform.position.y - transform.position.y) / _maxForceDistance;
            verticalForceFraction = Mathf.Clamp(verticalForceFraction, -1, 1);
            return verticalForceFraction;
        }
    }
}