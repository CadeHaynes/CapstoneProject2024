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
        private float _grabForceScaler;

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
            _grabForceScaler = CalculateGrabForceScaler();
        }

        private float CalculateAppliedForceScaler()
        {
            return Mathf.Clamp(_inputReader.InputData.SwingForce.magnitude, 0, 1);
        }

        private float CalculateHorizontalScaler()
        {
            return Mathf.Clamp(_inputReader.InputData.SwingForce.x, -1, 1);
        }

        private float CalculateVerticalScaler()
        {
            return Mathf.Clamp(_inputReader.InputData.SwingForce.y, -1, 1);
        }

        private float CalculateGrabForceScaler()
        {
            return Mathf.Clamp(_inputReader.InputData.GrabForce.magnitude, 0, 1);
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
        public float GrabForceScaler { get { return _grabForceScaler; } }
        public float PlayerMass { get { return _playerMass; } }
    }
}
