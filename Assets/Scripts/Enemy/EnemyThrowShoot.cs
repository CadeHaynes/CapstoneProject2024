using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyThrowShoot : EnemyShoot
    {
        public override void Fire()
        {
            Debug.Log("Throwing frags!");
        }
    }
}