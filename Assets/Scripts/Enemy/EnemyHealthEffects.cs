using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
*   This script may end up being a copy of PlayerHealthEffects for the most part,
*   but will make it separate anyway for easier editing of one without affecting the other.
*/

namespace Cade.Enemy
{
    public class EnemyHealthEffects : MonoBehaviour
    {
        [SerializeField] GameObject bloodParticles;

        public void SprayBlood()
        {
            Instantiate(bloodParticles, transform);
        }
    }
}