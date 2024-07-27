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
        [SerializeField] int score;
        [SerializeField] int scoreLoss;
        [SerializeField] float timeIncrement;

        [Header("HUD Variables")]
        private Text text;

        [Header("Killstreak Variables")]
        [SerializeField] float killstreakMultiplier;
        [SerializeField] float killstreakIncrement;

        private float scoreTimer = 0;
        private float killstreakTimer;


        public int Score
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

            if (text)
            {
                text.text = "Score: " + score;
            }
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
        }

        public void UpdateScore(int newScore)
        {
            score += newScore;
            
            if (text)
            {
                text.text = "Score: " + score;
            }
        }

        public void UpdateScoreEnemy(int newScore)
        {
            int killstreakScore = newScore;

            if (killstreakTimer != 0)
            {
                killstreakScore = Mathf.RoundToInt(killstreakScore * killstreakMultiplier);
            }

            score += killstreakScore;

            if (text)
            {
                text.text = "Score: " + score;
            }
        }
    }
}