using Score;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LoadScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    
    private void Start()
    {
        _text.text = "Last Score: " + PlayerPrefs.GetFloat("lastScore");
    }
}
