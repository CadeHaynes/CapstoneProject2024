using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class ThrowFire : GunFire
    {
        [Header("Grenade-Specific Properties")]
        [SerializeField] float height = 2;
        [SerializeField] EnemyRagdollBalance balancer;

        public override void Fire(Vector3 aimPos)
        {      
            GameObject bulletClone = Instantiate(bullet, barrelPos.position, Quaternion.identity);
            Rigidbody2D bulletRb = bulletClone.GetComponent<Rigidbody2D>();

            bulletRb.velocity = InitialVelocity(aimPos);
            
            bulletClone.GetComponent<TemporaryCollisionControl>().SetTarget(aimPos);
            balancer.LimbRotation(Muscle.Category.FrontArm, 45 + transform.rotation.z);
        }

        Vector2 InitialVelocity(Vector3 target)
        {
            float displaceX = target.x - transform.position.x;
            float displaceY = target.y - transform.position.y;
            float actualHeight = displaceY + height;

            actualHeight = Mathf.Max(0, actualHeight);

            Vector2 velocityY = Vector2.up * Mathf.Sqrt(-2 * Physics.gravity.y * actualHeight);
            Vector2 velocityX = new Vector2(displaceX, 0) / (Mathf.Sqrt(-2 * actualHeight / Physics.gravity.y) + Mathf.Sqrt(2 * (displaceY - actualHeight) / Physics.gravity.y));

            return velocityX + velocityY * -Mathf.Sign(Physics.gravity.y);
        }
    }
}
