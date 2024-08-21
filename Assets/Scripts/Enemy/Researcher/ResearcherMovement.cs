using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class ResearcherMovement : MonoBehaviour
    {
        [SerializeField] BaseRagdollBalance balancer;
        //[SerializeField] Animator anim;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] float speed;
        bool shouldMove = false;

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            //anim.SetBool("isAlive", balancer.alive);

            if (shouldMove && balancer.alive)
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
                rb.AddForce(new Vector2(speed, 0));
            }
        }

        public void SetBoolTrue()
        {
            shouldMove = true;
        }

        public void SetBoolFalse()
        {
            shouldMove = false;
        }
    }
}
