using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class InputReader : MonoBehaviour
    {
        /*
         * This class handles reading the player's inputs.
         */

        /*
         * _pi is a reference to the PlayerInputs script.
         * _aim determines the direction the player is aiming.
         * _move determines which direction the player wants to move an object.
         * _force determines which direction the player wants to add forces to the player.
         * _shoot records whether or not the shoot button is pressed/held.
         * _lock records whether or not the lock button is pressed/held.
         * _extend records whether or not the extend button is pressed/held.
         * _retract records whether or not the retract button is pressed/held.
         */
        private PlayerInputs _pi;
        private InputAction _aim;
        private InputAction _move;
        private InputAction _force;
        private InputAction _swing;
        private InputAction _grab;
        private InputAction _lock;
        private InputAction _extend;
        private InputAction _retract;

        /*
         * InputData is a public struct that holds all the current player input values.
         * It is to be called by other classes to determine the player input data.
         * It has the current mouse position and left click states.
         */
        public Inputs InputData;

        /*
         * Called when the script is initalised
         * Creates a new PlayerInputs script.
         */
        private void Awake()
        {
            _pi = new PlayerInputs();
        }

        /*
         * Called when the script is activated.
         * Initialises and activates all the input actions
         */
        private void OnEnable()
        {
            _aim = _pi.Controller.Aim;
            _aim.Enable();

            _move = _pi.Controller.MoveObject;
            _move.Enable();

            _force = _pi.Controller.AddForce;
            _force.Enable();

            _swing = _pi.Controller.Swing;
            _swing.Enable();

            _grab = _pi.Controller.Grab;
            _grab.Enable();

            _lock = _pi.Controller.Lock;
            _lock.Enable();

            _extend = _pi.Controller.Extend;
            _extend.Enable();

            _retract = _pi.Controller.Retract;
            _retract.Enable();
        }

        /*
        * Called when the script is deactivated.
        * deactivates all the input actions
        */
        private void OnDisable()
        {
            _aim.Disable();
            _move.Disable();
            _force.Disable();
            _swing.Disable();
            _grab.Disable();
            _lock.Disable();
            _extend.Disable();
            _retract.Disable();
        }

        /*
         * Called every frame
         * Updates the Inputs struct to the current player input data.
         */
        private void Update()
        {
            GetInputs();
        }

        /*
         * Called to update the player data struct
         * 
         * Converts the mouse position from psoition relative to the screen to be relative to the world co-ordinates.
         * Applies these values to the struct.
         */
        private void GetInputs()
        {
            InputData = new Inputs
            {
                Aim = _aim.ReadValue<Vector2>(),
                Move = _move.ReadValue<Vector2>(),
                Force = _force.ReadValue<Vector2>(),
                SwingPressed = _swing.triggered,
                SwingHeld = _swing.IsPressed(),
                GrabPressed = _grab.triggered,
                GrabHeld = _grab.IsPressed(),
                LockPressed = _lock.triggered,
                LockHeld = _lock.IsPressed(),
                ExtendPressed = _extend.triggered,
                ExtendHeld = _extend.IsPressed(),
                RetractHeld = _retract.IsPressed(),
                RetractPressed = _extend.IsPressed(),
            };
        }

        /*
         * The struct that stores the input data
         * 
         */
        public struct Inputs
        {
            public Vector2 Aim;
            public Vector2 Move;
            public Vector2 Force;
            public bool SwingPressed;
            public bool SwingHeld;
            public bool GrabPressed;
            public bool GrabHeld;
            public bool LockPressed;
            public bool LockHeld;
            public bool ExtendPressed;
            public bool ExtendHeld;
            public bool RetractPressed;
            public bool RetractHeld;
        }
    }
}
