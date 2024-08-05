using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Score
{
    public class ScoreTracker : MonoBehaviour
    {
        [Header("Generic Variables")]
        [SerializeField] float score;
        [SerializeField] float scoreLoss;
        [SerializeField] float timeIncrement;
        [SerializeField] float increaseIncrement;

        private float displayScore;
        private float currentIncreaseIncrement;

        [Header("HUD Variables")]
        private Text text;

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
            displayScore = score;            
        }

        void Update()
        {
            scoreTimer += Time.deltaTime;

            if (scoreTimer >= timeIncrement)
            {
                scoreTimer -= timeIncrement;
                UpdateScore(-scoreLoss);
            }

            if (killstreakTimer > 0)
            {
                killstreakTimer -= Time.deltaTime;

                if (killstreakTimer >= killstreakIncrement)
                {
                    killstreakTimer = 0;
                }
            }

            if (displayScore != score)
            {
                UpdateDisplayScore();
            }

            //Displays the current value of displayScore
            if (text)
            {
                text.text = "Score: " + (int)displayScore;
            }
        }

        public void UpdateScore(float newScore)
        {
            score += newScore;
        }

        public void UpdateScoreEnemy(float newScore)
        {
            float killstreakScore = newScore;

            if (killstreakTimer != 0)
            {
                killstreakScore *= killstreakMultiplier;
            }

            score += killstreakScore;
        }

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
            */

            displayScore += increment;

            if ((displayScore > score && increment > 0) || (displayScore < score && increment < 0))
            {
                displayScore = score;
            }
        }
    }
}