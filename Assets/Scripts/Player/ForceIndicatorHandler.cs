using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerMovement
{
    public class ForceIndicatorHandler : MonoBehaviour
    {
        [SerializeField] private float _movementSpeed;
        [SerializeField] private float _deadzone;
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private GameObject _forceIndicator;

        private Rigidbody2D _rb;

        private Vector2 _direction;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            GetDirection();
            ApplyVelocity();
        }

        private void GetDirection()
        {
            _direction = transform.position;
            _direction = _inputReader.InputData.Aim - _direction;
            _direction.Normalize();
        }

        private void ApplyVelocity()
        {
            if (Vector2.Distance(transform.position, _inputReader.InputData.Aim) > _deadzone)
            {
                _rb.velocity = _direction * _movementSpeed;
            }
            else
            {
                _rb.velocity = Vector2.zero;
            }
        }
    }
}