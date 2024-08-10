using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class ForceCalculator : MonoBehaviour
    {
        [SerializeField] Rigidbody2D[] _ragdollRigidbodies;

        private InputReader _inputReader;
        private CrosshairController _crosshairController;

        private float _appliedForceScaler;
        private float _horizontalForceScaler;
        private float _verticalForceScaler;

        private float _playerMass;

        private void Awake()
        {
            _inputReader = GetComponent<InputReader>();
            _crosshairController = GetComponent<CrosshairController>();
            _playerMass = CalculatePlayerMass();
        }

        private void Update()
        {
            _appliedForceScaler = CalculateAppliedForceScaler();
            _horizontalForceScaler = CalculateHorizontalScaler();
            _verticalForceScaler = CalculateVerticalScaler();
        }

        private float CalculateAppliedForceScaler()
        {
            return Mathf.Clamp(_inputReader.InputData.Aim.magnitude, 0, 1);
        }

        private float CalculateHorizontalScaler()
        {
            return Mathf.Clamp(_inputReader.InputData.Aim.x, -1, 1);
        }

        private float CalculateVerticalScaler()
        {
            return Mathf.Clamp(_inputReader.InputData.Aim.y, -1, 1);
        }

        private float CalculatePlayerMass()
        {
            float mass = 0;

            foreach (Rigidbody2D rb in _ragdollRigidbodies)
            {
                mass += rb.mass;
            }

            return mass;
        }

        public float AppliedForceScaler { get { return _appliedForceScaler; } }
        public float HorizontalForceSclaer { get { return _horizontalForceScaler; } }
        public float VerticalForceScaler { get { return _verticalForceScaler; } }
        public float PlayerMass { get { return _playerMass; } }
    }
}
