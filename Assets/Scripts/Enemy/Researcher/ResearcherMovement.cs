using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class ResearcherMovement : MonoBehaviour
    {
        [SerializeField] BaseRagdollBalance balancer;
        [SerializeField] Animator anim; //will be used for transitioning between idle and running, currently not implemented.
        [SerializeField] Rigidbody2D rb;
        [SerializeField] float speed;
        [SerializeField] TriggerOffset floorTrigger; //detects if there is a floor ahead of the researcher
        //[SerializeField] TriggerOffset wallTrigger; //detects if there is a wall ahead of the researcher (isn't currently implemented)
        public bool shouldMove = false;
        public bool activeCD = true;
        float moveCD = 0.1f;
        float currentCD = 0;

        void FixedUpdate()
        {
            if (balancer.alive && activeCD)
            {
                if (currentCD <= 0)
                {
                    shouldMove = true;
                }
                else
                {
                    currentCD -= Time.deltaTime;
                    shouldMove = false;
                }
            }
            
            //anim.SetBool("isAlive", balancer.alive);

            if (shouldMove && balancer.alive)
            {
                anim.SetBool("isRunning", true);
                rb.velocity = new Vector2(0, rb.velocity.y);
                rb.AddForce(new Vector2(speed, 0));

                /*
                This if statement checks for whether the researcher should change directions while running.
                The conditions are controlled by his moving direction, whether or not he is currently flipped, and if the triggerbox is overlapping with a hookable surface.
                */
                if ((!floorTrigger.overlap && !balancer.flipped && speed > 0) //This line is if he is moving to the right & hasn't been flipped (so he would be currently facing right)
                    || (!floorTrigger.overlap && balancer.flipped && speed < 0)) //This line is the opposite of above (moving left and has been flipped, making him currently face to the left)
                {
                    speed *= -1;
                    rb.gameObject.transform.position += new Vector3(0, 1, 0); //this is to minimise his foot from clipping into the ground upon flipping.
                    floorTrigger.offset.x *= -1;
                    currentCD = moveCD;
                    rb.AddForce(new Vector2(speed*2, 0));

                    if (balancer.flipped)
                    {
                        balancer.flipped = false;
                        rb.gameObject.transform.localScale = new Vector3(1, 1, 1);
                    }
                    else
                    {
                        balancer.flipped = true;
                        rb.gameObject.transform.localScale = new Vector3(-1, 1, 1);
                    }
                }
            }
            else
            {
                anim.SetBool("isRunning", false);
            }
        }

        /*
        These below are used by the Unity Animation Events
        */
        public void SetBoolTrue()
        {
            shouldMove = true;
        }

        public void SetBoolFalse()
        {
            shouldMove = false;
        }

        public void ActivateCD()
        {
            activeCD = true;
        }

        public void DeActivateCD()
        {
            activeCD = false;
        }
    }
}
