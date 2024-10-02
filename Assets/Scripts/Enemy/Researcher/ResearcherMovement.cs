using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Enemy
{
    public class ResearcherMovement : MonoBehaviour
    {
        [SerializeField] BaseRagdollBalance balancer;
        [SerializeField] Animator anim; //will be used for transitioning between idle and running, currently not implemented.
        [SerializeField] Rigidbody2D rb;
        [SerializeField] float speed;
        [SerializeField] float flipYForce; //This is for finetuning/removing the small "hop" the scientist does when flipping to reduce foot clipping into ground

        [Header("Active Trigger Variables")]
        [SerializeField] float activeRadius;
        [SerializeField] LayerMask radiusLayerMask;
        bool activeTriggered = false;

        [Header("Trigger Hitboxes")]
        [SerializeField] TriggerOffset floorTrigger; //detects if there is a floor ahead of the researcher
        [SerializeField] TriggerOffset wallTrigger; //detects if there is a wall ahead of the researcher
        [SerializeField] TriggerOffset groundTrigger; //detects if there is ground below of the researcher
        [SerializeField] TriggerOffset interactableTrigger; //detects interactables in front of the researcher
        public bool shouldMove = false;
        public bool activeCD = true;
        float moveCD = 0.1f;
        float currentCD = 0;
        Rigidbody2D frontFootRb;
        Rigidbody2D backFootRb;
        PhysicsMaterial2D mat;

        void Start()
        {
            speed *= transform.localScale.x;
            frontFootRb = GameObject.Find("Researcher_Body/Researcher_UpperLeg/Researcher_LowerLeg/Researcher_Foot").GetComponent<Rigidbody2D>();
            backFootRb = GameObject.Find("Researcher_Body/Researcher_UpperLeg1/Researcher_LowerLeg1/Researcher_Foot1").GetComponent<Rigidbody2D>();
            mat = frontFootRb.sharedMaterial;
        }

        void FixedUpdate()
        {
            /*
            if (activeTriggered)
            {
                activeTriggered = false;
            }
            */

            Collider2D[] cols = Physics2D.OverlapCircleAll(rb.transform.position, activeRadius);

            foreach (Collider2D col in cols)
            {
                if (radiusLayerMask == (radiusLayerMask | (1<< col.gameObject.layer)))
                {
                    if (!activeTriggered)
                    {
                        activeTriggered = true;
                    }
                }
            }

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

            if (shouldMove && balancer.alive && activeTriggered)
            {
                anim.SetBool("isRunning", true);
                rb.velocity = new Vector2(0, rb.velocity.y);
                rb.AddForce(new Vector2(speed, 0));

                /*
                This if statement checks for whether the researcher should change directions while running.
                The conditions are controlled by his moving direction, whether or not he is currently flipped, and if the triggerbox is overlapping with a hookable surface.
                */
                if (groundTrigger.overlap && TriggerCheck())
                {
                    speed *= -1;
                    rb.gameObject.transform.position += new Vector3(0, flipYForce * gameObject.transform.lossyScale.x, 0); //this is to minimise his foot from clipping into the ground upon flipping.
                    floorTrigger.offset.x *= -1;
                    wallTrigger.offset.x *= -1;
                    interactableTrigger.offset.x *= -1;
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

            if (activeTriggered && frontFootRb && backFootRb)
            {
                frontFootRb.sharedMaterial = mat;
                backFootRb.sharedMaterial = mat;
            }
            else if (!activeTriggered && frontFootRb && backFootRb)
            {
                frontFootRb.sharedMaterial = null;
                backFootRb.sharedMaterial = null;
            }
        }

        bool TriggerCheck()
        {
            return
            ((!floorTrigger.overlap || wallTrigger.overlap || interactableTrigger.overlap) && !balancer.flipped && speed > 0) //This line is if he is moving to the right & hasn't been flipped (so he would be currently facing right)
            || 
            ((!floorTrigger.overlap || wallTrigger.overlap || interactableTrigger.overlap) && balancer.flipped && speed < 0); //This line is the opposite of above (moving left and has been flipped, making him currently face to the left) 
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
