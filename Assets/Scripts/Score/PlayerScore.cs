using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Score;

namespace PlayerHealth
{
    public class PlayerScore : MonoBehaviour
    {
        [SerializeField] ScoreTracker scoreTracker;
        [SerializeField] float damageScoreMultiplier;

        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void AddScore(int newScore)
        {
            if (scoreTracker)
            {
                int finalScore = Mathf.FloorToInt(newScore * damageScoreMultiplier);
                scoreTracker.UpdateScore(finalScore);
            }
        }
    }
}
