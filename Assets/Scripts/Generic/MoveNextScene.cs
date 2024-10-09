using Score;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveNextScene : MonoBehaviour
{
    [SerializeField] private string nextScene;
    [SerializeField] private ScoreTracker _scoreTracker;

    public void NextScene()
    {
        _scoreTracker = GameObject.Find("ScoreDisplay").GetComponent<ScoreTracker>();


        SceneManager.LoadScene(nextScene, LoadSceneMode.Single);

        if (_scoreTracker != null)
        {
            PlayerPrefs.SetFloat("lastScore", _scoreTracker.Score);
        }
    }
}
