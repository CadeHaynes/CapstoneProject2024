using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Score
{
    public class ScorePopUp : MonoBehaviour
    {
        [Header("Display Variables")]
        [SerializeField] float lifeTime;
        [SerializeField] float fadeTime;

        [Header("Animation Variables")]
        [SerializeField] Rigidbody2D rb;
        [SerializeField] float totalForce;
        
        [Header("Font Variables")]
        [SerializeField] List<Sprite> numbers = new List<Sprite>();
        [SerializeField] List<GameObject> digits = new List<GameObject>();
        
        [Header("Other Variables")]
        [SerializeField] bool shouldDestroy;
        [SerializeField] float rotationDegree;
        [SerializeField] int bloodInterval;

        private int storedValue;
        private bool alive;
        private float fadeDur;
        private float storedFloat;
        private string xString = "x";
        private string periodString = ".";

        public void SetUp(int score)
        {
            storedValue = score;
            alive = true;

            //This if statement is for the Score Pop Ups from enemies
            if (rb)
            {
                float randomizedForceX = Random.Range(0, totalForce);
                float randomizedForceY = totalForce - randomizedForceX;

                //This if statement is to provide a 50% chance that the X force is negative
                int coinFlip = Mathf.RoundToInt(Random.Range(0,2));
                if (coinFlip == 1)
                {
                    randomizedForceX *= -1;
                }

                var randomizedVector = new Vector2(randomizedForceX, randomizedForceY);

                rb.AddForce(randomizedVector, ForceMode2D.Impulse);
            }

            foreach (GameObject digit in digits)
            {
                digit.SetActive(false);
            }

            SetValues(true);
        }

        //This is the SetUp function specifically for the Score streak - as it requires a float to display correctly
        public void SetUp(float mult)
        {
            storedFloat = Mathf.Round(mult * 10f) * 0.1f;
            alive = true;

            foreach (GameObject digit in digits)
            {
                digit.SetActive(false);
            }

            SetValues(false);
        }

        void SetValues(bool intCheck)
        {
            string numberString = storedValue.ToString();

            if (!intCheck)
            {
                numberString = "x" + storedFloat.ToString();

                if (numberString.Length == 2)
                {
                    numberString += ".0";
                }
            }

            string[] digitArray = new string[numberString.Length];

            for (int i = 0; i < numberString.Length; i++)
            {
                digitArray[i] = numberString[i].ToString();

                if (!digits[i].activeSelf)
                {
                    digits[i].SetActive(true);
                }

                if (i < digits.Count && digitArray[i] != null)
                {
                    SpriteRenderer renderer = digits[i].GetComponent<SpriteRenderer>();
                    
                    if (renderer)
                    {
                        if (i < storedValue/bloodInterval)
                        {
                            renderer.sprite = numbers[int.Parse(digitArray[i])+10];
                        }
                        else
                        {
                            renderer.sprite = numbers[int.Parse(digitArray[i])];
                        }
                    }
                    else
                    {
                        UnityEngine.UI.Image image = digits[i].GetComponent<UnityEngine.UI.Image>();

                        if (image)
                        {
                            if (digitArray[i] == ".")
                            {
                                image.sprite = numbers[20];
                                //this will use the period from the font in the future.
                            }
                            else if (digitArray[i] == "x")
                            {
                                image.sprite = numbers[21];
                                //this will use the x from the font in the future.
                            }
                            else if (i < storedValue/bloodInterval)
                            {
                                image.sprite = numbers[int.Parse(digitArray[i])+10];
                            }
                            else
                            {
                                image.sprite = numbers[int.Parse(digitArray[i])];
                            }
                        }
                    }

                    AlignCenter(digits[i], numberString.Length, i);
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

        void AlignCenter(GameObject digit, int scoreLength, int digitPos)
        {
            var digitTransform = digit.GetComponent<RectTransform>();

            if (digitTransform)
            {
                //Checks the remainder of the division, then uses the appropriate equation for position
                float firstDigitPos = (scoreLength % 2 == 0)
                ? (scoreLength / 2) - 0.5f //Even position equation
                : (scoreLength - 1) / 2.0f; //Odd position equation
                
                float currentDigitPos = firstDigitPos - digitPos;

                digitTransform.localPosition = new Vector3(currentDigitPos * -digitTransform.sizeDelta.x, digit.transform.localPosition.y);
            }
        }

        public void RandomRotate()
        {
            transform.eulerAngles = new Vector3(0, 0);
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, Random.Range(-rotationDegree, rotationDegree));
        }

        public void ResetRotate()
        {
            transform.eulerAngles = new Vector3(0, 0);
        }

        public void AddRed(int streak)
        {
            foreach (GameObject digit in digits)
            {
                var digitRenderer = digit.GetComponent<SpriteRenderer>();
                
                if (digitRenderer)
                {
                    digitRenderer.color = new Color(digitRenderer.color.r, 1 - (streak / 20f), 1 - (streak / 20f), digitRenderer.color.a);
                }
                else
                {
                    var digitImage = digit.GetComponent<UnityEngine.UI.Image>();

                    if (digitImage)
                    {
                        digitImage.color = new Color(digitImage.color.r, 1 - (streak / 20f), 1 - (streak / 20f), digitImage.color.a);
                    }
                }
            }
        }

        bool IsNum(string test)
        {
            switch (test)
            {
                case "0":
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                case "8":
                case "9":
                    return true;
                default:
                    return false;
            }
        }
    }
}
