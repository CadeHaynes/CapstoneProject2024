using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace EnemyAI
{
    public abstract class EnemyClass : MonoBehaviour
    {
        protected BoxCollider2D box_collider;
        protected Rigidbody2D rigid_body;
        protected NavMeshAgent nav_agent;

        //---------- FOV Cone ----------- //
        [Header("Vision Cone")]
        public float radius;
        public float angle;
        public float delay = 1.0f;
        public bool canSeePlayer;
        public bool isAttacking = false;
        
        [Header("Masks")]
        public GameObject playerObject;
        public LayerMask targetMask;
        public LayerMask obstructionMask;
        private Vector3 _directToTarget;

        protected void Start()
        {
            box_collider = GetComponent<BoxCollider2D>();
            rigid_body = GetComponent<Rigidbody2D>();
            nav_agent = GetComponent<NavMeshAgent>();
        }

        protected void Update()
        {

        }

        protected IEnumerator FOVRoutine()
        {
            WaitForSeconds wait = new WaitForSeconds(delay);
            while (true)
            {
                yield return wait;
                FieldOfViewCheck();
            }
        }

        private void FieldOfViewCheck() //FOV for finding Player
        {
            Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);

            if (rangeChecks.Length != 0)
            {
                Transform target = rangeChecks[0].transform;
                _directToTarget = (target.position - transform.position).normalized;
                if (Vector3.Angle(transform.forward, _directToTarget) < angle / 2)
                {
                    float distToTarget = Vector3.Distance(transform.position, target.position);

                    if (!Physics.Raycast(transform.position, _directToTarget, distToTarget, obstructionMask))
                        canSeePlayer = true;
                    else
                        canSeePlayer = false;
                }
                else
                    canSeePlayer = false;
            }
            else if (canSeePlayer)
                canSeePlayer = false;
        }
    }
}
