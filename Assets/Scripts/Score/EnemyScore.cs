using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Score;
using System.Xml.Serialization;

namespace Enemy
{
    public class EnemyScore : MonoBehaviour
    {
        [SerializeField] ScoreTracker scoreTracker;
        [SerializeField] Transform scorePos;

        void Start()
        {
            scoreTracker = GameObject.Find("ScoreDisplay").GetComponent<ScoreTracker>();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void AddScore(int newScore)
        {
            if (scoreTracker)
            {
                scoreTracker.UpdateScoreEnemy(Mathf.RoundToInt(newScore / 10) * 10, scorePos);
            }
        }
    }
}
