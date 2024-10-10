using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RuntimeControl : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Camera.main.GetComponent<PlayerCamera>().CancelSlomo();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Camera.main.GetComponent<PlayerCamera>().CancelSlomo();
            SceneManager.LoadScene("SplashScreen");
        }
    }
}
