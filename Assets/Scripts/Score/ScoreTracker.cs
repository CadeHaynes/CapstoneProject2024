using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using FMODUnity;
using Unity.Mathematics;
using Unity.VisualScripting;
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
        [SerializeField] GameObject bloodParticle;
        [SerializeField] float bloodParticleSize;
        [SerializeField] Vector3 bloodPos;

        [Header("HUD Variables")]
        private Text text;
        private Text bonusText;
        [SerializeField] bool displayBonusScore;
        [SerializeField] GameObject enemyScoreText;

        [Header("Score Streak Variables")]
        [SerializeField] float streakMultiplier;
        [SerializeField] float streakDuration;

        private float scoreTimer = 0;
        private float streakTimer;
        private float currentStreak = 1;

        [SerializeField] GameObject scorePopUpDisplay;
        [SerializeField] ScorePopUp scoreFontDisplay;
        [SerializeField] ScorePopUp scoreStreakDisplay;
        [SerializeField] Animator anim;
        [SerializeField] float scoreStreakScaleCap;

        private Vector3 scoreFontLocalScale;
        private Vector3 scoreFontStreakScale;
        private Vector3 scoreFontStartPos;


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
                scoreFontLocalScale = scoreFontDisplay.transform.localScale;
                scoreFontStreakScale = scoreFontLocalScale;
                scoreFontStartPos = scoreFontDisplay.transform.localPosition;
            }

            if (scoreStreakDisplay)
            {
                scoreStreakDisplay.SetUp(currentStreak);
            }
        }

        void Update()
        {
            if (text && bonusText)
            {
                finalScore = Mathf.RoundToInt(finalScore / 10) * 10;

                if (streakTimer > 0)
                {
                    streakTimer -= Time.deltaTime;

                    if (streakTimer < 0)
                    {
                        streakTimer = 0;
                        currentStreak = 1;

                        if (scoreFontDisplay)
                        {
                            scoreFontDisplay.ResetRotate();
                        }

                        if (scoreStreakDisplay)
                        {
                            scoreStreakDisplay.SetUp(1f);
                        }
                    }
                }

                if (scoreFontDisplay)
                {
                    //scoreFontDisplay.transform.localScale = scoreFontLocalScale;
                    int streakNum = Mathf.FloorToInt(1 + ((currentStreak - 1) / streakMultiplier)); 
                    scoreFontDisplay.AddRed(streakNum);
                }

                if (bonusScore > 0)
                {
                    scoreTimer += Time.deltaTime;
                    bonusText.text = "+" + (int)bonusScore;
                    UpdateBonusScore();
                }
                else
                {
                    bonusScore = 0;
                    bonusText.text = "";
                    score = finalScore;
                }

                if (!isIncrementing)
                {
                    //score = finalScore;
                }

                //Displays the current value of displayScore
                text.text = "Score: " + (int)score;
                //print(score + ", " + bonusScore + ", IsIncrementing = " + isIncrementing);
            }
        }

        void LateUpdate()
        {
            if (currentStreak < scoreStreakScaleCap)
            {
                scoreFontDisplay.transform.localScale *= currentStreak;
                scoreFontDisplay.transform.localPosition = new Vector3(scoreFontStartPos.x, scoreFontStartPos.y - (100 * scoreFontDisplay.transform.localScale.y), scoreFontStartPos.z);
            }
            else
            {
                scoreFontDisplay.transform.localScale *= scoreStreakScaleCap;
                scoreFontDisplay.transform.localPosition = new Vector3(scoreFontStartPos.x, scoreFontStartPos.y - (100 * scoreFontDisplay.transform.localScale.y), scoreFontStartPos.z);
            }
        }

        public void UpdateScore(float newScore)
        {
            InterruptIncrement();
            finalScore += newScore;
            bonusScore += newScore;
            scoreTimer = 0;

            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

            if (anim)
            {
                if (stateInfo.IsName("ScorePulse"))
                {
                    anim.Play("ScorePulse", 1);
                }
                else
                {
                    anim.Play("ScorePulse", 0);
                }
            }

            if (bloodParticle)
            {
                var canvas = GetComponentInParent<Canvas>();
                int streakNum = Mathf.FloorToInt(1 + ((currentStreak - 1) / streakMultiplier)); 

                if (canvas)
                {
                    for (int i = 0; i < streakNum * 1.5; i++)
                    {
                        var particleClone = Instantiate(bloodParticle);
                        particleClone.transform.localScale *= bloodParticleSize;
                        particleClone.transform.position = cam.ScreenToWorldPoint(new Vector3(Screen.width * bloodPos.x, Screen.height * bloodPos.y));
                        particleClone.AddComponent<BloodFollowCam>().SetFollow(cam, new Vector3(Screen.width * bloodPos.x, Screen.height * bloodPos.y));
                    }
                }
            }
        }

        public void UpdateScoreEnemy(float newScore, Transform scorePos)
        {
            float streakScore = newScore;

            if (streakTimer != 0)
            {
                streakScore *= currentStreak;
                //print(streakScore);
            }
            streakTimer = streakDuration;
            currentStreak += streakMultiplier;

            if (scoreStreakDisplay)
            {
                //int streakNum = Mathf.FloorToInt(1 + ((currentStreak - 1) / streakMultiplier)); 
                scoreStreakDisplay.SetUp(currentStreak);
            }

            //Text display here
            if (enemyScoreText)
            {
                var enemyScoreDupe = Instantiate(enemyScoreText, this.transform);
                var enemyScoreDupeDisplay = enemyScoreDupe.GetComponent<EnemyScoreDisplay>();
                enemyScoreDupeDisplay.ActivateDisplay(scorePos, cam, streakScore);
            }

            if (scorePopUpDisplay)
            {
                var testScoreDupe = Instantiate(scorePopUpDisplay, scorePos.position, Quaternion.identity);
                var dupeDisplay = testScoreDupe.GetComponent<ScorePopUp>();
                dupeDisplay.SetUp(Mathf.RoundToInt(streakScore));
            }

            UpdateScore(streakScore);
        }

        //This is the same as UpdateScoreEnemy without Transform stuff, currently unused
        public void UpdateScoreStreak(float newScore)
        {
            float streakScore = newScore;

            if (streakTimer != 0)
            {
                streakScore *= streakMultiplier;
            }
            streakTimer = streakDuration;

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

                if ((int)bonusScore <= 0)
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
    }
}