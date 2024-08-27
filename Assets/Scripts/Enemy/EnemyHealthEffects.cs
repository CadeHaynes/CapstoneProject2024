using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
*   This script may end up being a copy of PlayerHealthEffects for the most part,
*   but will make it separate anyway for easier editing of one without affecting the other.
*/

namespace Enemy
{
    public class EnemyHealthEffects : MonoBehaviour
    {
        [SerializeField] private GameObject bloodParticles;
        [SerializeField] private GameObject bloodInjuryParticles;
        [SerializeField] private BodyInjuries.BodyInjuries bodyInjuries;
        [SerializeField] private GameObject[] _bloodSplatPrefabs;
        private const int INJURY_COUNT = 12;

        public void SprayBlood()
        {
            Instantiate(bloodParticles, transform);
        }

        public void SprayInjuryBlood()
        {
            Instantiate(bloodInjuryParticles, transform);
        }

        public void DeathEffects()
        {
            BloodSplat();
            SprayInjuryBlood();
            for (int i = 0; i < INJURY_COUNT; i++)
                bodyInjuries.Injure();
        }

        public void BloodSplat()
        {
            Instantiate(_bloodSplatPrefabs[Random.Range(0, _bloodSplatPrefabs.Length)], transform.position, Quaternion.identity);
        }
    }
}