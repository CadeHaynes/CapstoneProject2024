using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyArcShoot : EnemyShoot
    {
        public override void Fire() //Instead of firing bullets, will damage the player (damaging functionality to be implemented)
        {
            Debug.Log("Zap!");

            if (Vector3.Distance(target.transform.position, transform.position) <= range)
            {
                //This is where you would call the methods/scripts which would damage the player/target
            }
        }
    }
}

