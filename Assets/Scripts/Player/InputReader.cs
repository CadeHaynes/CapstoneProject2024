using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static InputReader;

public class InputReader : MonoBehaviour
{
    #region External References
    //External References
    private PlayerInputs pi;
    private InputAction aim;
    private InputAction shoot;
    #endregion

    private void Awake()
    {
        //Assign Component References
        pi = new PlayerInputs();
    }

    private void OnEnable()
    {
        //Enable Input System
        aim = pi.Player.Aim;
        aim.Enable();

        shoot = pi.Player.Shoot;
        shoot.Enable();
    }

    private void OnDisable()
    {
        //Disbale Input System
        aim.Disable();

        shoot.Disable();
    }

    // Update is called once per frame
    private void Update()
    {
        GetInputs();
    }

    public Inputs inputs;

    private void GetInputs()
    {
        Vector2 mousePos = aim.ReadValue<Vector2>();
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);

        inputs = new Inputs
        {
            aim = mousePos,
            shootPressed = shoot.triggered,
            shootHold = shoot.IsPressed()
        };
    }

    //Struct to be used to store the player input in a convient place
    public struct Inputs
    {
        public bool shootHold;
        public bool shootPressed;
        public Vector2 aim;
    }
}
