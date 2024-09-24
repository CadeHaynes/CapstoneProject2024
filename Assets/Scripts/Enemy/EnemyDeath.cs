using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using PlayerHealth;

namespace Enemy
{
    public class EnemyDeath : MonoBehaviour
    {
        [Header("Debug Controls")]
        public bool logMessages = false;

        [Header("Reference Variables")]
        [SerializeField] BaseRagdollBalance balancer;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] EnemyDamageSensor enemyDamageSensor;
        [SerializeField] EnemyHealthEffects enemyHealthEffects;
        private Collider2D[] limbColliders;

        [Header("Damage Variables")]
        [SerializeField] float maxSeverity;
        [SerializeField] float minSpeed;

        [Header("Score Variables")]
        [SerializeField] EnemyScore enemyScore;
        [SerializeField] int killScore;

        void Start()
        {
            rb = gameObject.GetComponent<Rigidbody2D>();
            balancer = gameObject.GetComponentInParent<BaseRagdollBalance>();
            enemyDamageSensor = gameObject.GetComponent<EnemyDamageSensor>();
            enemyHealthEffects = gameObject.GetComponent<EnemyHealthEffects>();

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

        /*
        void DamageEnemy(Damage damage)
        {
            if (logMessages) Debug.Log(damage.Severity);

            if (damage.Severity >= minSeverity)
            {
                balancer.alive = false;
            }
        }
        */

        void OnCollisionEnter2D(Collision2D col)
        {
            //Debug - prints the collided gameobject
            if (logMessages) Debug.Log(col.gameObject);

            CollisionDamage(col);
        }

        public void OnLimbCollision(Collision2D col, GameObject limb) //Note - currently the limb parameter isn't used, though could be useful later/for debugging
        {
            //Debug - prints the collided gameobject
            if (logMessages)
            {
                Debug.Log(col.gameObject);
            }

            CollisionDamage(col);
        }

        private void Kill()
        {
            balancer.alive = false;
            enemyHealthEffects.DeathEffects();
            enemyScore.AddScore(killScore);
        }

        void CollisionDamage(Collision2D col)
        {
            var hazard = col.gameObject.GetComponentInChildren<Hazard>();

            if (rb && balancer && enemyDamageSensor && enemyHealthEffects)
            {
                var colRb = col.gameObject.GetComponent<Rigidbody2D>();

                /*
                *   Player collision & damage determination
                */
                if ((col.gameObject.layer == LayerMask.NameToLayer("Player") || col.gameObject.layer == LayerMask.NameToLayer("Interactable")) && balancer.alive)
                {
                    if (colRb)
                    {
                        if (logMessages)
                        {
                            Debug.Log(col.gameObject + " speed: " + colRb.velocity.magnitude);
                        }

                        if (colRb.velocity.magnitude >= minSpeed && !enemyDamageSensor.CheckColliderInMemory(col.collider))
                        {
                            Kill();
                            enemyDamageSensor.SetColliderMemory(col.collider); //this actually isnt relevant right now, but would make it so that the enemy can't be hurt multiple times quickly by the same collider
                        }
                    } 
                }
                /*
                *   Hazard collision & damage determination
                */
                else if (hazard)
                {
                    if (colRb && balancer.alive)
                    {
                        if (logMessages)
                            Debug.Log(hazard.GetDamage(colRb.velocity.magnitude).Severity);

                        enemyDamageSensor.AddHazards(hazard.GetDamage(colRb.velocity.magnitude).Severity);
                        
                        if (hazard.GetDamage(colRb.velocity.magnitude).Severity > 0.0f) enemyHealthEffects.SprayBlood();

                        if (enemyDamageSensor.HazardDamage >= maxSeverity)
                        {
                            Kill();
                        }
                    }
                }
            }
            else if (logMessages)
            {
                Debug.Log("rb: " + rb + "\nbalancer: " + balancer + "\nenemyDamageSensor: " + enemyDamageSensor + "\nenemyHealthEffects: " + enemyHealthEffects);
            }
        }
    }
}
