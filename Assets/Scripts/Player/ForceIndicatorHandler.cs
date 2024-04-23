using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerMovement
{
    /*
     * This class handles the movement of the indicator object.
     * The indicator object helps the player determine what forces they are/will be applying the ragdoll.
     */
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

        /*
         * _rb is an external reference to a rigidbody.
         */
        private Rigidbody2D _rb;

        /*
         * _direction is a data variable that stores a 2D vector in the direction of the mouse's current position.
         */
        private Vector2 _direction;

        /*
         * This method is called when the script is initialised.
         * 
         * This instantiates the external reference variables.
         */
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        /*
         * This method is called every frame.
         * It handles updating the direction and velocity of the indicator.
         */
        private void Update()
        {
            GetDirection();
            ApplyVelocity();
        }

        /*
         * This method calculates the direction away from the indicator that the mouse is in.
         */
        private void GetDirection()
        {
            _direction = transform.position;
            _direction = _inputReader.InputData.Aim - _direction;
            _direction.Normalize();
        }

        /*
         * Updates the velocity of the object to ensure it is always moving towards the mouse.
         * If the indicator is within deadzone range we do not want the object ot move.
         * Otherwise we calculate the velocity by multiplying the direction by the movement speed.
         */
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