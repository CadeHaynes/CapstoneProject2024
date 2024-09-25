using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using FMODUnity;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Animations;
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
        private Camera cam;
        private float bonusScore;
        private float finalScore;
        private float currentIncreaseIncrement;
        private bool isIncrementing = false;

        [Header("HUD Variables")]
        private Text text;
        private Text bonusText;
        [SerializeField] bool displayBonusScore;
        [SerializeField] GameObject enemyScoreText;

        [Header("Score Streak Variables")]
        [SerializeField] float streakMultiplier;
        [SerializeField] float streakIncrement;

        private float scoreTimer = 0;
        private float streakTimer;

        [SerializeField] GameObject scorePopUpDisplay;
        [SerializeField] ScorePopUp scoreFontDisplay;
        [SerializeField] Animator anim;

        private bool _debugLogs = false;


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
            cam = GameObject.Find("Main Camera").GetComponent<Camera>();
            text = GetComponent<Text>();
            bonusText = GameObject.Find("BonusScoreDisplay").GetComponent<Text>();
            finalScore = score;
            currentIncreaseIncrement = increaseIncrement;

            //Hides bonusText (sets text to completely transparent) if displayBonusScore isn't true
            if (!displayBonusScore)
            {
                bonusText.CrossFadeAlpha(0.0f, 0, true); 
            }

            if (scoreFontDisplay)
            {
                scoreFontDisplay.SetUp(Mathf.FloorToInt(score));
            }
        }

        void Update()
        {
            if (text && bonusText)
            {
                if (streakTimer > 0)
                {
                    streakTimer -= Time.deltaTime;

                    if (streakTimer < 0)
                    {
                        streakTimer = 0;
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
            if (anim == null) return;
            
            InterruptIncrement();
            finalScore += newScore;
            bonusScore += newScore;
            scoreTimer = 0;

            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

            if (anim)
            {
                if (stateInfo.IsName("ScorePulse"))
                {
                    if (_debugLogs) Debug.Log("layer 1");
                    anim.Play("ScorePulse", 1);
                }
                else
                {
                    if (_debugLogs) Debug.Log("layer 0");
                    anim.Play("ScorePulse", 0);
                }
            }
        }

        /*
        * Pending update to UpdateScoreEnemy functionality
        * - Will need to take a Transform as a parameter
        * - Uses that Transform to print the score the player would receive above the enemy
        * - 
        */
        public void UpdateScoreEnemy(float newScore, Transform scorePos)
        {
            float streakScore = newScore;

            if (streakTimer != 0)
            {
                streakScore *= streakMultiplier;
            }
            streakTimer = streakIncrement;

            //Text display here
            if (enemyScoreText)
            {
                var enemyScoreDupe = Instantiate(enemyScoreText, this.transform);
                var enemyScoreDupeDisplay = enemyScoreDupe.GetComponent<EnemyScoreDisplay>();
                enemyScoreDupeDisplay.ActivateDisplay(scorePos, cam, streakScore);
            }

            if (scorePopUpDisplay
)
            {
                var testScoreDupe = Instantiate(scorePopUpDisplay, scorePos.position, Quaternion.identity);
                var dupeDisplay = testScoreDupe.GetComponent<ScorePopUp>();
                dupeDisplay.SetUp(Mathf.FloorToInt(streakScore));
            }

            UpdateScore(streakScore);
        }

        //This is the same as UpdateScoreEnemy without Transform stuff
        public void UpdateScoreStreak(float newScore)
        {
            float streakScore = newScore;

            if (streakTimer != 0)
            {
                streakScore *= streakMultiplier;
            }
            streakTimer = streakIncrement;

            UpdateScore(streakScore);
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

                if (scoreFontDisplay)
                {
                    scoreFontDisplay.SetUp(Mathf.FloorToInt(score));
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