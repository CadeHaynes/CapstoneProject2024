using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class TriggerOffset : MonoBehaviour
    {
        [SerializeField] GameObject obj;
        [SerializeField] BaseRagdollBalance balancer;
        [SerializeField] LayerMask layerMask;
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

            transform.position = obj.transform.position + offset * gameObject.transform.lossyScale.x;
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (layerMask == (layerMask | (1<<col.gameObject.layer)))
            {
                overlap = true;
            }
        }

        void OnTriggerExit2D(Collider2D col)
        {
            if (layerMask == (layerMask | (1<<col.gameObject.layer)))
            {
                overlap = false;
            }
        }
    }
}
