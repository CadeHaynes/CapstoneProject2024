using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LoadGrade : MonoBehaviour
{
    [SerializeField] private Sprite[] _gradeSprites;
    [SerializeField] private float[] _scoreThresholds;

    private SpriteRenderer _spriteRenderer;
    private float _score;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _score = PlayerPrefs.GetFloat("lastScore");

        if (_scoreThresholds.Length != _gradeSprites.Length)
        {
            Debug.LogError("Grade count do not match threshold count");
        }

        for (int i = 0; i < _scoreThresholds.Length; i++)
        {
            if (_score > _scoreThresholds[i])
            {
                _spriteRenderer.sprite = _gradeSprites[i];
                break;
            }
        }
    }
}
