using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyThrowShoot : EnemyShoot
    {
        [Header("Grenade-Specific Properties")]
        [SerializeField] float height = 2;

        public override void Fire()
        {
            if (logMessages) Debug.Log("Throwing frag!");
            
            GameObject bulletClone = Instantiate(bullet, barrelPos.position, Quaternion.identity);
            //bulletClone.SetActive(true);
            Rigidbody2D bulletRb = bulletClone.GetComponent<Rigidbody2D>();

            //bulletRb.useGravity = true;
            bulletRb.velocity = InitialVelocity();
            
            bulletClone.GetComponent<TemporaryCollisionControl>().SetTarget(target.transform.position);
        }

        Vector2 InitialVelocity()
        {
            float displaceX = target.transform.position.x - transform.position.x;
            float displaceY = target.transform.position.y - transform.position.y;
            float actualHeight = displaceY + height;

            actualHeight = Mathf.Max(0, actualHeight);

            if (logMessages) Debug.Log(displaceY + " and " + actualHeight);

            Vector2 velocityY = Vector2.up * Mathf.Sqrt(-2 * Physics.gravity.y * actualHeight);
            Vector2 velocityX = new Vector2(displaceX, 0) / (Mathf.Sqrt(-2 * actualHeight / Physics.gravity.y) + Mathf.Sqrt(2 * (displaceY - actualHeight) / Physics.gravity.y));

            return velocityX + velocityY * -Mathf.Sign(Physics.gravity.y);
        }
    }
}