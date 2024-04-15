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
        }
    }
}

