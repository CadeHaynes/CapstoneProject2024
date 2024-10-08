using System.Collections;
using System.Collections.Generic;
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
        [SerializeField] GameObject residualMark;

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

                if (col.relativeVelocity.magnitude >= minSpeed)
                {
                    //death logic here
                    Instantiate(explosion, transform.position, Quaternion.identity);
                    
                    gameObject.SetActive(false);

                    isDead = true;

                    if (residualMark != null)
                    {
                        Instantiate(residualMark, transform.position, Quaternion.identity);
                    }
                }
            }
        }
    }
}