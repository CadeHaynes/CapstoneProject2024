using Score;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LoadScore : MonoBehaviour
{
    [SerializeField] private GameObject[] _numbers;
    [SerializeField] private Sprite[] _numberSprites;
    private void Start()
    {
        string text = PlayerPrefs.GetFloat("lastScore").ToString();
        Debug.Log(text.Length);

        float offset = 0.5f - text.Length/2;

        for (int i = 0; i < text.Length; i++)
        {
            _numbers[i].GetComponent<SpriteRenderer>().sprite = _numberSprites[int.Parse(text[i].ToString())];

            _numbers[i].transform.localPosition = new Vector2(offset, _numbers[i].transform.localPosition.y);
            _numbers[i].SetActive(true);

            offset += 1f;
        }
    }
}
