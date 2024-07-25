using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Score;
using System.Xml.Serialization;

namespace Cade.Enemy
{
    public class EnemyScore : MonoBehaviour
    {
        [SerializeField] ScoreTracker scoreTracker;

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
                scoreTracker.UpdateScoreEnemy(newScore);
            }
        }
    }
}
