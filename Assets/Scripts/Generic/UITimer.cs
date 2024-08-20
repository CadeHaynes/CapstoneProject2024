using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITimer : MonoBehaviour
{
    [SerializeField] Text text;
    [SerializeField] float startTime;
    float currentTime;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Awake()
    {
        currentTime = startTime;

        UpdateDisplayTime();
    }

    // Update is called once per frame
    void Update()
    {
        currentTime -= Time.deltaTime;

        UpdateDisplayTime();        
    }

    void UpdateDisplayTime()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        int milliseconds = Mathf.FloorToInt((currentTime * 1000) % 1000);

        string displayTime = string.Format("{0:0}:{1:00}:{2:000}", minutes, seconds, milliseconds);

        text.text = displayTime;
    }
}
