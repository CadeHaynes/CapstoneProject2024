using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Score
{
    public class ScoreTracker : MonoBehaviour
    {
        [Header("Generic Variables")]
        [SerializeField] float score;
        //[SerializeField] float scoreLoss;
        [SerializeField] float timeIncrement;
        [SerializeField] float increaseIncrement;

        private float bonusScore;
        private float finalScore;
        private float currentIncreaseIncrement;
        private bool isIncrementing = false;

        [Header("HUD Variables")]
        private Text text;
        private Text bonusText;

        [Header("Killstreak Variables")]
        [SerializeField] float killstreakMultiplier;
        [SerializeField] float killstreakIncrement;

        private float scoreTimer = 0;
        private float killstreakTimer;


        public float Score
        {
            get
            {
                return score;
            }
        }

        void Start()
        {
            
        }

        void Awake()
        {
            text = GetComponent<Text>();
            bonusText = GameObject.Find("BonusScoreDisplay").GetComponent<Text>();
            finalScore = score;
            currentIncreaseIncrement = increaseIncrement;
        }

        void Update()
        {
            if (text && bonusText)
            {
                /*
                scoreTimer += Time.deltaTime;

                if (scoreTimer >= timeIncrement)
                {
                    scoreTimer -= timeIncrement;
                    UpdateScore(-scoreLoss);
                }
                */

                if (killstreakTimer > 0)
                {
                    killstreakTimer -= Time.deltaTime;

                    if (killstreakTimer < 0)
                    {
                        killstreakTimer = 0;
                    }
                }

                if (bonusScore > 0)
                {
                    scoreTimer += Time.deltaTime;
                    bonusText.text = "+" + (int)bonusScore;
                    UpdateBonusScore();
                }
                else
                {
                    bonusText.text = "";
                }

                //Displays the current value of displayScore
                text.text = "Score: " + (int)score;
            }
        }

        public void UpdateScore(float newScore)
        {
            InterruptIncrement();
            finalScore += newScore;
            bonusScore += newScore;
            scoreTimer = 0;
        }

        public void UpdateScoreEnemy(float newScore)
        {
            float killstreakScore = newScore;

            if (killstreakTimer != 0)
            {
                killstreakScore *= killstreakMultiplier;
            }
            killstreakTimer = killstreakIncrement;

            UpdateScore(killstreakScore);
        }

        void InterruptIncrement()
        {
            if (isIncrementing)
            {
                isIncrementing = false;
                score = finalScore;
                bonusScore = 0;
            }
        }

        void UpdateBonusScore()
        {
            if (scoreTimer >= timeIncrement)
            {
                isIncrementing = true;
                
                if (currentIncreaseIncrement <= 0)
                {
                    currentIncreaseIncrement = increaseIncrement;
                }

                currentIncreaseIncrement -= Time.deltaTime;
                var value = bonusScore / currentIncreaseIncrement;

                score += value;
                bonusScore -= value;

                if ((int)bonusScore == 0)
                {
                    bonusScore = 0;
                    score = finalScore;
                    scoreTimer = 0;
                    isIncrementing = false;
                }
            }
            else
            {
                isIncrementing = false;
            }
        }

        /*
        void UpdateDisplayScore()
        {
            float value = score - displayScore;
            float increment = value/increaseIncrement;
            increment *= Time.deltaTime;
            
            /*
            if (increment <= 1 && increment > 0)
            {
                increment = 1;
            }
            else if (increment < 0 && increment >= -1)
            {
                increment = -1;
            }
            

            displayScore += increment;

            if ((displayScore > score && increment > 0) || (displayScore < score && increment < 0))
            {
                displayScore = score;
            }
        }
        */
    }
}