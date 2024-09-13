using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
        if (Input.anyKeyDown)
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
