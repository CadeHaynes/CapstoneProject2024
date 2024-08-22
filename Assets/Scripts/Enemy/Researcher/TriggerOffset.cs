using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class TriggerOffset : MonoBehaviour
    {
        [SerializeField] GameObject obj;
        [SerializeField] BaseRagdollBalance balancer;
        public Vector3 offset;
        public bool overlap = false;

        void Update()
        {
            /*
            if (!overlap)
            {
                if ((balancer.flipped && offset.x > 0) || (!balancer.flipped && offset.x < 0))
                {
                    offset.x *= -1;
                }
            }
            */

            transform.position = obj.transform.position + offset;
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject.layer == LayerMask.NameToLayer("Hookable"))
            {
                overlap = true;
            }
        }

        void OnTriggerExit2D(Collider2D col)
        {
            if (col.gameObject.layer == LayerMask.NameToLayer("Hookable"))
            {
                overlap = false;
            }
        }
    }
}
