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
            Debug.Log("Throwing frag!");
            
            GameObject bulletClone = Instantiate(bullet, transform);
            bulletClone.SetActive(true);
            Rigidbody bulletRb = bulletClone.GetComponent<Rigidbody>();

            bulletRb.useGravity = true;
            bulletRb.velocity = InitialVelocity();
            
            bulletClone.GetComponent<TemporaryCollisionControl>().SetTarget(player.transform.position);
        }

        Vector3 InitialVelocity()
        {
            float displaceY = player.transform.position.y - transform.position.y;
            float actualHeight = displaceY + height;
            
            Vector3 displaceXZ = new Vector3(player.transform.position.x - transform.position.x, 0, player.transform.position.z - transform.position.z);

            Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * Physics.gravity.y * actualHeight);
            Vector3 velocityXZ = displaceXZ / (Mathf.Sqrt(-2 * actualHeight / Physics.gravity.y) + Mathf.Sqrt(2 * (displaceY - actualHeight) / Physics.gravity.y));

            return velocityXZ + velocityY * -Mathf.Sign(Physics.gravity.y);
        }
    }
}