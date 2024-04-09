using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerMovement
{
    public class InputReader : MonoBehaviour
    {
        /// <summary>
        /// This class is responsible for reading the inputs from the mouse in relation to the player movement.
        /// A struct will store this information
        /// aim refers to the current mouse position
        /// shoot refers to an attempt to fire the "grappling hook"
        /// The struct will be a public variable named InputData
        /// </summary>

        #region External References
        //External References
        private PlayerInputs _pi;
        private InputAction _aim;
        private InputAction _shoot;
        #endregion

        public Inputs InputData;

        private void Awake()
        {
            //Assign Component References
            _pi = new PlayerInputs();
        }

        private void OnEnable()
        {
            //Stores input actions into variables
            //Enables the input actions so they can be read
            _aim = _pi.Player.Aim;
            _aim.Enable();

            _shoot = _pi.Player.Shoot;
            _shoot.Enable();
        }

        private void OnDisable()
        {
            //Disbales the input system when not active
            _aim.Disable();

            _shoot.Disable();
        }

        private void Update()
        {
            //Reads the inputs on every frame
            GetInputs();
        }

        private void GetInputs()
        {
            //Used to update the InputData variable with the current inputs of the player

            //Records the current mouse position and converts it to world co-ordinates
            Vector3 mousePos = _aim.ReadValue<Vector2>();
            mousePos = Camera.main.ScreenToWorldPoint(mousePos);
            mousePos.z = 0;

            //Adds the input data to the struct
            InputData = new Inputs
            {
                Aim = mousePos,
                ShootPressed = _shoot.triggered,
                ShootHold = _shoot.IsPressed()
            };
        }

        //Struct to be used to store the player input in a convient place
        public struct Inputs
        {
            //Whether the player holds the fire button
            public bool ShootHold;

            //The frame in which the player presses the fire button
            public bool ShootPressed;

            //The current mouse position
            public Vector3 Aim;
        }
    }
}
