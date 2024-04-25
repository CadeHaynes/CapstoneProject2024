using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Cade.Testing
{
    public class PlayMoveFORTESTING : MonoBehaviour
    {
        public Rigidbody2D rb;
        public float speed = 5f;
        public InputAction playerControls;

        Vector2 moveDirection = Vector2.zero;

        void OnEnable()
        {
            playerControls.Enable();
        }

        void OnDisable()
        {
            playerControls.Disable();
        }

        void Start()
        {
            
        }

        void Update()
        {
            moveDirection = playerControls.ReadValue<Vector2>();
        }

        void FixedUpdate()
        {
            rb.velocity = new Vector2(moveDirection.x * speed, moveDirection.y * speed);
        }
    }
}

