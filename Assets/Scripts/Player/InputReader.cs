using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.AllocatorManager;

namespace Player
{
    public class InputReader : MonoBehaviour
    {
        /*
         * This class reads the player inputs and stores them for other classes to access
         * There should not really be a need for more than one of these at any time
         */

        public static InputReader Instance;

        /*
         * _pi is a reference to the PlayerInputs script
         * _swingShootInput is used to determine when the player wants to shoot the swinging tentacle
         * _swingAimInput is used to determine where the player is aiming the swinging tentacle
         * _swingForceInput is the swing force the player is trying to apply
         * _grabShootInput is used to determine when the player wants to shoot the grabbing tentacle
         * _grabAimInput is used to determine where the player is aiming the grabbing tentacle
         * _grabForceInput is the grab force the player is trying to apply
         * _lockInput is used to dtermine when the payer wants to lock in place
         * _extendInput is an alternative button to extend the swing tentacle
         * _retractInput is an alternative button to retract the swing tentacle
         */
        private PlayerInputs _pi;
        private InputAction _swingShootInput;
        private InputAction _swingAimInput;
        private InputAction _swingForceInput;
        private InputAction _grabShootInput;
        private InputAction _grabAimInput;
        private InputAction _grabForceInput;
        private InputAction _lockInput;
        private InputAction _extendInput;
        private InputAction _retractInput;

        /*
         * _swingShootPressed is active the frame that the player presses the swinging tentacle shoot button
         * _swingShootHeld is active while the player holds the swinging tentacle shoot button
         * _swingAimDirection is the aim direction for the swinging tentacle
         * _swingForceDirection is the direction to apply swinging forces
         * 
         * _grabShootPressed is active the frame that the player presses the grabbing tentacle shoot button
         * _grabShootHeld is active while the player holds the grabbing tentacle shoot button
         * _grabAimDirection is the aim direction for the grabbing tentacle
         * _grabForceDirection is the direction to apply grabbing forces
         * 
         * _lockPressed is active the frame that the player presses the lock button
         * _lockHeld is active while the player holds the lock button
         * 
         * _extendPressed is active the frame that the player presses the extend button
         * _extendHeld is active while the player holds the extend button
         * _retractPressed is active the frame that the player presses the retract button
         * _retractHels is active while the player holds the retract button
         */
        private bool _swingShootPressed;
        private bool _swingShootHeld;
        private Vector2 _swingAimDirection;
        private Vector2 _swingForceDirection;

        private bool _grabShootPressed;
        private bool _grabShootHeld;
        private Vector2 _grabAimDirection;
        private Vector2 _grabForceDirection;

        private bool _lockPressed;
        private bool _lockHeld;

        private bool _extendPressed;
        private bool _extendHeld;
        private bool _retractPressed;
        private bool _retractHeld;

        private void Awake()
        {
            _pi = new PlayerInputs();

            if (Instance == null)
            {
                Instance = this;
            }
        }

        private void OnEnable()
        {
            _swingShootInput = _pi.Controller.SwingShoot;
            _swingShootInput.Enable();

            _swingAimInput = _pi.Controller.SwingAim;
            _swingAimInput.Enable();

            _swingForceInput = _pi.Controller.SwingForce;
            _swingForceInput.Enable();

            _grabShootInput = _pi.Controller.GrabShoot;
            _grabShootInput.Enable();

            _grabAimInput = _pi.Controller.GrabAim;
            _grabAimInput.Enable();

            _grabForceInput = _pi.Controller.GrabForce;
            _grabForceInput.Enable();

            _lockInput = _pi.Controller.Lock;
            _lockInput.Enable();

            _extendInput = _pi.Controller.Extend;
            _extendInput.Enable();

            _retractInput = _pi.Controller.Retract;
            _retractInput.Enable();
        }

        private void OnDisable()
        {
            _swingShootInput.Disable();
            _swingAimInput.Disable();
            _swingForceInput.Disable();
            _grabShootInput.Disable();
            _grabAimInput.Disable();
            _grabForceInput.Disable();
            _lockInput.Disable();
            _extendInput.Disable();
            _retractInput.Disable();
        }

        private void Update()
        {
            GetPlayerInputs();
        }

        public static InputReader GetInstance()
        {
            return Instance;
        }

        /*
         * This function is called to update the variables storing the player inputs
         */
        private void GetPlayerInputs()
        {
            _swingShootPressed = _swingShootInput.triggered;
            _swingShootHeld = _swingShootInput.IsPressed();
            _swingAimDirection = _swingAimInput.ReadValue<Vector2>();
            _swingForceDirection = _swingForceInput.ReadValue<Vector2>();

            _grabShootPressed = _grabShootInput.triggered;
            _grabShootHeld = _grabShootInput.IsPressed();
            _grabAimDirection = _grabAimInput.ReadValue<Vector2>();
            _grabForceDirection = _grabForceInput.ReadValue<Vector2>();

            _lockPressed = _lockInput.triggered;
            _lockHeld = _lockInput.IsPressed();

            _extendPressed = _extendInput.triggered;
            _extendHeld = _extendInput.IsPressed();
            _retractPressed = _retractInput.triggered;
            _retractHeld = _retractInput.IsPressed();
        }

        /*
         * This method is called to override the default player bindings
         * action refers to the name of the action to override
         * json is the new input source
         */
        public void UpdateBindings(string action, string json)
        {
            _pi.FindAction(action).LoadBindingOverridesFromJson(json);
        }

        /*
         * These are the public getters for the player inputs
         * Call these from classes that need to read the player's inputs
         */
        public bool SwingShootPressed { get { return _swingShootPressed; } }
        public bool SwingShootHeld { get { return _swingShootHeld; } }
        public Vector2 SwingAimDirection { get { return _swingAimDirection; } }
        public Vector2 SwingForceDirection { get { return _swingForceDirection; } }

        public bool GrabShootPressed { get { return _grabShootPressed; } }
        public bool GrabShootHeld { get { return _grabShootHeld; } }
        public Vector2 GrabAimDirection { get { return _grabAimDirection; } }
        public Vector2 GrabForceDirection { get { return _grabForceDirection; } }

        public bool LockPressed {  get { return _lockPressed; } }
        public bool LockHeld {  get { return _lockHeld; } }
        
        public bool ExtendPressed {  get { return _extendPressed; } }
        public bool ExtendHeld {  get { return _extendHeld; } }
        public bool RetractPressed {  get { return _retractPressed; } }
        public bool RetractHeld { get { return _retractHeld; } }
    }
}
