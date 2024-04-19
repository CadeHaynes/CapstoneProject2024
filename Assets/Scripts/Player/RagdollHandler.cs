using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerMovement
{
    public class RagdollHandler : MonoBehaviour
    {
        public Rigidbody2D _rb;
        public GameObject[] _attachedObjects; // Array of objects attached via hinge joints
        private Vector2 _lastPosition;

        void FixedUpdate()
        {
            // Calculate the offset between the current position of the kinematic body and its last position
            Vector2 offset = _rb.position - _rb.position;

            // Update the positions of the attached objects based on the kinematic body's movement
            foreach (GameObject obj in _attachedObjects)
            {
                Rigidbody2D objRb = obj.GetComponent<Rigidbody2D>();
                if (objRb != null)
                {
                    // Update the position of the attached object
                    objRb.MovePosition(objRb.position + offset);
                }
            }

            // Update the last position of the kinematic body
            _lastPosition = _rb.position;
        }
    }
}
