using System.Collections;
using System.Collections.Generic;
using PlayerHealth;
using Unity.Mathematics;
using UnityEngine;

namespace Environment
{
    public class PropDeath : MonoBehaviour
    {
        [SerializeField] Rigidbody2D rb;
        [SerializeField] float minSpeed;
        [SerializeField] float minSeverity;
        [SerializeField] GameObject explosion;

        bool isDead = false;

        void Start()
        {
            if (!rb)
            {
                rb = gameObject.GetComponent<Rigidbody2D>();
            }
        }

        void Update()
        {
            
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            DamageCheck(col);
        }

        void DamageCheck(Collision2D col)
        {
            if (rb && !isDead)
            {
                var colRb = col.gameObject.GetComponent<Rigidbody2D>();

                if (colRb.velocity.magnitude >= minSpeed || rb.velocity.magnitude >= minSpeed)
                {
                    //death logic here
                    Instantiate(explosion, transform.position, Quaternion.identity);
                    
                    gameObject.SetActive(false);

                    isDead = true;
                }
            }
        }
    }
}