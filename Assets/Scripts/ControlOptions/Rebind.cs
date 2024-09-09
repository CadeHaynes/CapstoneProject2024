using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

public class Rebind : MonoBehaviour
{
    [SerializeField] private InputActionReference _actionToRemap;
    [SerializeField] private TextMeshProUGUI _text;

    private InputReader _inputReader;

    private string _defaultBinding;

    private void Awake()
    {
        string binding = InputControlPath.ToHumanReadableString(_actionToRemap.action.bindings[0].effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
        SetTextToBinding(binding);

        _defaultBinding = _actionToRemap.action.SaveBindingOverridesAsJson();
    }

    private void Start()
    {
        _inputReader = InputReader.GetInstance();
    }

    private void SetTextToBinding(string val)
    {
        _text.text = val;
    }

    public void RebindAction()
    {
        EventSystem.current.SetSelectedGameObject(null);
        _actionToRemap.action.Disable();

        _actionToRemap.action.PerformInteractiveRebinding()
            .OnComplete(callback =>
            {
                //Convert the binding to a readable form and apply it to the label
                string newBinding = InputControlPath.ToHumanReadableString(callback.action.bindings[0].effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
                SetTextToBinding(newBinding);

                callback.Dispose();

                //Get the new binding and apply it to the inputReader object
                string overrides = _actionToRemap.action.SaveBindingOverridesAsJson();
                _inputReader.UpdateBindings(_actionToRemap.action.name, overrides);

                _actionToRemap.action.Enable();
            })
            .Start();
    }

    public void SwitchInput()
    {
        EventSystem.current.SetSelectedGameObject(null);
        _actionToRemap.action.Disable();

        if (_actionToRemap.action.bindings[0].effectivePath == "<Gamepad>/rightStick")
        {
            _actionToRemap.action.ApplyBindingOverride("<Gamepad>/leftStick");
        }
        else if (_actionToRemap.action.bindings[0].effectivePath == "<Gamepad>/leftStick")
        {
            _actionToRemap.action.ApplyBindingOverride("<Gamepad>/rightStick");
        }

        string newBinding = InputControlPath.ToHumanReadableString(_actionToRemap.action.bindings[0].effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
        SetTextToBinding(newBinding);

        Debug.Log(_inputReader);

        _inputReader.UpdateBindings(_actionToRemap.action.name, _actionToRemap.action.SaveBindingOverridesAsJson());
    }

    public void ResetToDefaultBinding()
    {
        _actionToRemap.action.LoadBindingOverridesFromJson(_defaultBinding);
        _inputReader.UpdateBindings(_actionToRemap.action.name, _defaultBinding);
        string binding = InputControlPath.ToHumanReadableString(_actionToRemap.action.bindings[0].effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
        SetTextToBinding(binding);
    }
}
