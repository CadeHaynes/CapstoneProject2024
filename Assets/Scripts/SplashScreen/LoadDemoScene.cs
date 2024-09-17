using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadDemoScene : MonoBehaviour
{
    [SerializeField] Image fade;
    [SerializeField] private float fadeSpeed;

    [SerializeField] private string demoSceneName;

    private bool loadNextScene;

    private void Update()
    {
        Gamepad gamepad = Gamepad.current;
        if (Input.GetMouseButtonDown(0) || gamepad.buttonSouth.wasPressedThisFrame)
        {
            loadNextScene = true;
        }

        if (loadNextScene)
        {
            SceneManager.LoadScene(demoSceneName);
        }

        if (fade.color.a >= 0.95)
        {
        }
    }
}
