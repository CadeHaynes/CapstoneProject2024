using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadDemoScene : MonoBehaviour
{
    [SerializeField] Image fade;
    [SerializeField] private float fadeSpeed;

    [SerializeField] private string demonSceneName;

    private bool loadNextScene;

    private void Update()
    {
        if (Input.anyKeyDown)
        {
            loadNextScene = true;
        }

        if (loadNextScene)
        {
            fade.color = new Color(fade.color.r, fade.color.g, fade.color.b, Mathf.Lerp(fade.color.a, 1, Time.deltaTime * fadeSpeed));
        }

        if (fade.color.a == 1)
        {
            SceneManager.LoadScene(demonSceneName);
        }
    }
}
