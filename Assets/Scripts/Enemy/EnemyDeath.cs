using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyDeath : MonoBehaviour
    {
        [Header("Debug Controls")]
        public bool logMessages = false;

        [Header("Reference Variables")]
        [SerializeField] EnemyRagdollBalance balancer;
        [SerializeField] Rigidbody2D rb;
        private Collider2D[] limbColliders;

        void Start()
        {
            rb = gameObject.GetComponent<Rigidbody2D>();
            balancer = gameObject.GetComponentInParent<EnemyRagdollBalance>();

            //Debug - check if rb & balancer are correctly stored
            if (logMessages)
            {
                Debug.Log(rb);
                Debug.Log(balancer);
            }

            limbColliders = GetComponentsInChildren<Collider2D>();
            foreach(Collider2D collider in limbColliders)
            {
                if (collider.gameObject != this.gameObject)
                {
                    EnemyLimbCollisionManager handler = collider.gameObject.AddComponent<EnemyLimbCollisionManager>();
                    handler.SetBody(this);
                }
            }
        }

        void Update()
        {
            
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            //Debug - prints the collided gameobject
            if (logMessages) Debug.Log(col.gameObject);

            if (rb && balancer)
            {
                if ((col.gameObject.layer == LayerMask.NameToLayer("Player") || col.gameObject.layer == LayerMask.NameToLayer("PlayerProjectile")) && balancer.alive)
                {
                    balancer.alive = false;
                }
            }
        }

        public void OnLimbCollision(Collision2D col, GameObject limb) //Note - currently the limb parameter isn't used, though could be useful later/for debugging
        {
            //Debug - prints the collided gameobject
            if (logMessages) Debug.Log(col.gameObject);

            if (rb && balancer)
            {
                if ((col.gameObject.layer == LayerMask.NameToLayer("Player") || col.gameObject.layer == LayerMask.NameToLayer("PlayerProjectile")) && balancer.alive)
                {
                    balancer.alive = false;
                }
            }
        }
    }
}
