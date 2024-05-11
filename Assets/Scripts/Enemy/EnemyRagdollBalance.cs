using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyRagdollBalance : MonoBehaviour
    {
        public Muscle[] muscles;

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            foreach (Muscle muscle in muscles)
            {
                muscle.Activate();
            }
        }
    }

    [System.Serializable]
    public class Muscle
    {
        public Rigidbody2D bone;
        public float restRotation;
        public float force;
        
        public void Activate()
        {
            bone.MoveRotation(Mathf.LerpAngle(bone.rotation, restRotation, force * Time.deltaTime));
        }
    }
}
