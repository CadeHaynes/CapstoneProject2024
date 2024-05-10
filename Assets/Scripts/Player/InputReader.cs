using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tentacle
{
    public class InputReader : MonoBehaviour
    {
        /*
         * This class handles reading the player's inputs.
         */

        /*
         * _pi is a reference to the PlayerInputs script.
         * _aim is a reference to the Aim action in the PlayerInputs script.
         * _shoot is a reference to the Shoot action in the PlayerInputs script.
         */
        private PlayerInputs _pi;
        private InputAction _aim;
        private InputAction _shoot;
        private InputAction _attack;
        private InputAction _delta;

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
            _aim = _pi.Player.Aim;
            _aim.Enable();

            _shoot = _pi.Player.Shoot;
            _shoot.Enable();

            _attack = _pi.Player.Attack;
            _attack.Enable();

            _delta = _pi.Player.MouseDelta;
            _delta.Enable();
        }

        /*
        * Called when the script is deactivated.
        * deactivates all the input actions
        */
        private void OnDisable()
        {
            _aim.Disable();

            _shoot.Disable();

            _attack.Disable();

            _delta.Disable();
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
            Vector2 mousePos = _aim.ReadValue<Vector2>();
            mousePos = Camera.main.ScreenToWorldPoint(mousePos);

            InputData = new Inputs
            {
                Aim = mousePos,
                ShootPressed = _shoot.triggered,
                ShootHold = _shoot.IsPressed(),
                AttackPressed = _attack.triggered,
                AttackHold = _attack.IsPressed(),
                MouseDelta = _delta.ReadValue<Vector2>(),
            };
        }

        /*
         * The struct that stores the input data
         * 
         * ShootHold refers to if the player holds the shoot button
         * ShootPressed is active the frame in which the player presses the fire button
         * Aim holds the current mouse position in world co-ordintares
         */
        public struct Inputs
        {
            public bool ShootHold;

            public bool ShootPressed;

            public bool AttackHold;

            public bool AttackPressed;

            public Vector2 Aim;

            public Vector2 MouseDelta;
        }
    }
}
