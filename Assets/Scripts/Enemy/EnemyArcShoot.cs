using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyArcShoot : EnemyShoot
    {
        bool renderGizmos = false; //for testing (raycasts a hit)

        /*public override void Fire() //Instead of firing bullets, will damage the player (damaging functionality to be implemented)
        {
            if (logMessages) Debug.Log("Zap!");
            renderGizmos = false;

            if (Vector3.Distance(target.transform.position, transform.position) <= range)
            {
                //This is where you would call the methods/scripts which would damage the player/target
                renderGizmos = true;
            }
        }*/

        void OnDrawGizmos()
        {
            if (renderGizmos)
            {
                Gizmos.color = Color.blue;
            }
            else
            {
                Gizmos.color = Color.clear;
            }

            Gizmos.DrawLine(transform.position, target.transform.position);
        }
    }
}

