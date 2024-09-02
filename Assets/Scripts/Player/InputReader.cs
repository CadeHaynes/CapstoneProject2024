using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class InputReader : MonoBehaviour
    {
        /*
         * This class handles reading the player's inputs.
         */
        public static InputReader Instance;

        /*
         * _pi is a reference to the PlayerInputs script.
         * 
         * _aim determines the direction the player is aiming.
         * _move determines which direction the player wants to move an object.
         * _force determines which direction the player wants to add forces to the player.
         * _shoot records whether or not the shoot button is pressed/held.
         * _lock records whether or not the lock button is pressed/held.
         * _extend records whether or not the extend button is pressed/held.
         * _retract records whether or not the retract button is pressed/held.
         */
        private PlayerInputs _pi;
        private InputAction _swingShoot;
        private InputAction _swingAim;
        private InputAction _swingForce;
        private InputAction _grabShoot;
        private InputAction _grabAim;
        private InputAction _grabForce;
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

            if (Instance == null)
            {
                Instance = this;
            }
        }

        public static InputReader GetInstance()
        {
            return Instance;
        }

        /*
         * Called when the script is activated.
         * Initialises and activates all the input actions
         */
        private void OnEnable()
        {
            _swingShoot = _pi.Controller.SwingShoot;
            _swingShoot.Enable();

            _swingAim = _pi.Controller.SwingAim;
            _swingAim.Enable();

            _swingForce = _pi.Controller.SwingForce;
            _swingForce.Enable();

            _grabShoot = _pi.Controller.GrabShoot;
            _grabShoot.Enable();

            _grabAim = _pi.Controller.GrabAim;
            _grabAim.Enable();

            _grabForce = _pi.Controller.GrabForce;
            _grabForce.Enable();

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
            _swingShoot.Disable();
            _swingAim.Disable();
            _swingForce.Disable();
            _grabShoot.Disable();
            _grabAim.Disable();
            _grabForce.Disable();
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
                SwingShootPressed = _swingShoot.triggered,
                SwingShootHeld = _swingShoot.IsPressed(),
                SwingAim = _swingAim.ReadValue<Vector2>(),
                SwingForce = _swingForce.ReadValue<Vector2>(),

                GrabShootPressed = _grabShoot.triggered,
                GrabShootHeld = _grabShoot.IsPressed(),
                GrabAim = _grabAim.ReadValue<Vector2>(),
                GrabForce = _grabForce.ReadValue<Vector2>(),

                LockPressed = _lock.triggered,
                LockHeld = _lock.IsPressed(),

                ExtendPressed = _extend.triggered,
                ExtendHeld = _extend.IsPressed(),
                RetractPressed = _retract.triggered,
                RetractHeld = _retract.IsPressed(),
            };
        }

        public void UpdateBindings(string action, string json)
        {
            _pi.FindAction(action).LoadBindingOverridesFromJson(json);
        }

        /*
         * The struct that stores the input data
         * 
         */
        public struct Inputs
        {
            public bool SwingShootPressed;
            public bool SwingShootHeld;
            public Vector2 SwingAim;
            public Vector2 SwingForce;

            public bool GrabShootPressed;
            public bool GrabShootHeld;
            public Vector2 GrabAim;
            public Vector2 GrabForce;

            public bool LockPressed;
            public bool LockHeld;

            public bool ExtendPressed;
            public bool ExtendHeld;
            public bool RetractPressed;
            public bool RetractHeld;
        }
    }
}
