using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Enemy
{
    public class EnemyLimbCollisionManager : MonoBehaviour
    {
        private EnemyDeath body;
        private Vector3 pos;
        //private bool collDisabled = false;
        private Rigidbody2D rb;
        //private Collider2D clip;

        // Start is called before the first frame update
        void Start()
        {
            rb = gameObject.GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void Update()
        {
            /*
            if (collDisabled)
            {
                HingeJoint2D joint2D = gameObject.GetComponent<HingeJoint2D>();
                Vector2 dir = (joint2D.connectedAnchor - joint2D.anchor).normalized;

                rb.AddForce(dir * 2);
            
                RaycastHit2D[] hit = Physics2D.RaycastAll(gameObject.transform.position, dir, Vector3.Distance(gameObject.transform.position, gameObject.GetComponent<HingeJoint2D>().anchor));
                var collCheck = 0;

                for (int i = 0; i < hit.Length; i++)
                {
                    if (hit[i].collider.gameObject.layer == LayerMask.NameToLayer("Hookable"))
                    {
                        collCheck += 1;
                    }
                }

                if (collCheck != 0)
                {
                    Physics2D.IgnoreCollision(gameObject.GetComponent<BoxCollider2D>(), clip);
                    collDisabled = false;
                }
            }
            */
        }

        public void SetBody(EnemyDeath handler)
        {
            body = handler;
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            if (body)
            {
                body.OnLimbCollision(col, this.gameObject);
            }

            pos = gameObject.transform.position;
        }

        void OnCollisionStay2D(Collision2D col)
        {
            // I need to figure out how to make the ragdoll not clip into the tilemap, so for now all of this will be commented.
            // The above comment can be solved by adjusting Rigidbody values, so none of this is needed :) I'll maybe delete when researchers are finished

            /*
            if (body)
            {
                body.OnLimbStay(col, this.gameObject);
            }
            */

            /*
            HingeJoint2D joint2D = gameObject.GetComponent<HingeJoint2D>();
            if (joint2D)
            {
                Vector2 dir = (joint2D.anchor - joint2D.connectedAnchor).normalized;

                RaycastHit2D[] hit = Physics2D.RaycastAll(gameObject.transform.position, dir, Vector3.Distance(gameObject.transform.position, gameObject.GetComponent<HingeJoint2D>().anchor));
                var collCount = 0;

                for (int i = 0; i < hit.Length; i++)
                {
                    if (hit[i].collider.gameObject.layer == LayerMask.NameToLayer("Hookable"))
                    {
                        clip = hit[i].collider;
                        Physics2D.IgnoreCollision(gameObject.GetComponent<BoxCollider2D>(), hit[i].collider);
                        collDisabled = true;
                    }

                    if (hit[i].collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
                    {
                        collCount += 1;
                    }
                }

                if (collCount < 2 && !collDisabled)
                {
                    clip = col.collider;
                    Physics2D.IgnoreCollision(gameObject.GetComponent<BoxCollider2D>(), col.collider);
                    collDisabled = true;
                }
            }
            */

        }
    }
}
