using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cade.Menu
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] string _playSceneName;

        public void PlayGame()
        {
            SceneManager.LoadScene(sceneName:_playSceneName);
        }

        public void ExitGame()
        {
            Debug.Log("Quit");
            Application.Quit();
        }
    }
}
