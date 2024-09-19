using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ScorePopUp : MonoBehaviour
{
    [SerializeField] float lifeTime;
    [SerializeField] float fadeTime;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Vector2 force;
    [SerializeField] List<Sprite> numbers = new List<Sprite>();
    [SerializeField] List<GameObject> digits = new List<GameObject>();
    [SerializeField] bool shouldDestroy;

    private int storedValue;
    private bool alive;
    private float fadeDur;

    public void SetUp(int score)
    {
        storedValue = score;
        alive = true;

        if (rb)
        {
            rb.AddForce(force, ForceMode2D.Impulse);
        }

        SetValues();
    }

    void SetValues()
    {
        var numberString = storedValue.ToString();
        int[] digitArray = new int[numberString.Length];

        for (int i = 0; i < numberString.Length; i++)
        {
            digitArray[i] = int.Parse(numberString[i].ToString()); //you definitely dont need an array here, but its here.

            if (!digits[i].activeSelf)
            {
                digits[i].SetActive(true);
            }

            if (i < digits.Count)
            {
                SpriteRenderer renderer = digits[i].GetComponent<SpriteRenderer>();
                
                if (renderer)
                {
                    renderer.sprite = numbers[digitArray[i]];
                }
                else
                {
                    UnityEngine.UI.Image image = digits[i].GetComponent<UnityEngine.UI.Image>();

                    if (image)
                    {
                        image.sprite = numbers[digitArray[i]];
                    }
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (alive && lifeTime > 0)
        {
            lifeTime -= Time.deltaTime;
            
            if (lifeTime <= 0)
            {
                alive = false;
            }
        }
        else if (!alive && fadeTime > 0)
        {
            fadeDur += Time.deltaTime;

            foreach (GameObject digit in digits)
            {
                var display = digit.GetComponent<SpriteRenderer>();
                
                if (display)
                {
                    display.color = new Color(display.color.r, display.color.g, display.color.b, 1 - (fadeDur/fadeTime));
                }
            }

            if (fadeDur >= 3)
            {
                fadeTime = 0;
                fadeDur = 0;
                if (shouldDestroy)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
