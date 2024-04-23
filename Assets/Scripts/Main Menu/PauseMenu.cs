using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Cade.Menu
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] GameObject _menu;
        [SerializeField] InputAction _input;

        float _showMenu;

        void OnEnable()
        {
            _input.Enable();
        }

        void OnDisable()
        {
            _input.Disable();
        }

        void Update()
        {
            _showMenu = _input.ReadValue<float>();
            Debug.Log(_showMenu);

            if (_showMenu == 1 && !_menu.activeSelf)
            {
                _menu.SetActive(true);
            }

            if (_menu.activeSelf)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }
        }
    }
}
