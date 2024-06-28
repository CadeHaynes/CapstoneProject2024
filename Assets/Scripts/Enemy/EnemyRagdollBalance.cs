using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Cade.Enemy
{
    /*
    TO DO:
    - Make certain limbs accessible and modifiable by outside scripts
        (so the enemyShoot script would rotate arms + head to point at aimed position)
    - Stop balancing when enemy is killed/stunned/whatever
        (will just when a bool is set to true for testing)
    */
    public class EnemyRagdollBalance : MonoBehaviour
    {
        public Muscle[] muscles;
        
        //testing only
        public float _testHeadRotation;
        public float _testBodyRotation;
        public float _testFrontArmRotation;
        public float _testBackArmRotation;
        public float _testFrontLegRotation;
        public float _testBackLegRotation;
        //public float _testForce = 200f;
        public bool alive = true;
        public bool flipped;

        void Start()
        {
            
        }

        void Update()
        {
            foreach (Muscle muscle in muscles)
            {
                if (muscle.limbGroup == Muscle.Category.Head)
                {
                    muscle.SetRotation(_testHeadRotation, flipped);
                }
                if (muscle.limbGroup == Muscle.Category.Body)
                {
                    muscle.SetRotation(_testBodyRotation, flipped);
                }
                if (muscle.limbGroup == Muscle.Category.FrontArm)
                {
                    muscle.SetRotation(_testFrontArmRotation, flipped);
                }
                if (muscle.limbGroup == Muscle.Category.BackArm)
                {
                    muscle.SetRotation(_testBackArmRotation, flipped);
                }
                if (muscle.limbGroup == Muscle.Category.FrontLeg)
                {
                    muscle.SetRotation(_testFrontLegRotation, flipped);
                }
                if (muscle.limbGroup == Muscle.Category.BackLeg)
                {
                    muscle.SetRotation(_testBackLegRotation, flipped);
                }

                if (alive)
                {
                    //muscle.force = _testForce;

                    muscle.Activate();
                }
            }
        }
    }

    [System.Serializable]
    public class Muscle
    {
        public Rigidbody2D bone;
        public float restRotation;
        float currentRotation;
        public float force;
        public Category limbGroup;

        public enum Category
        {
            Head,
            Body,
            FrontArm,
            BackArm,
            FrontLeg,
            BackLeg,
        }
        
        public void Activate()
        {
            float finalForce = force;

            if (limbGroup == Category.FrontArm || limbGroup == Category.BackArm)
            {
                float angleDifference = Mathf.Abs(bone.rotation - currentRotation);
                //float lerpFactor = Mathf.Clamp01(1f - (angleDifference / 180f));
                //float finalForce = Mathf.Lerp(0, force, lerpFactor);
    
                float exponentialFactor = Mathf.Pow(2, -angleDifference);
                finalForce = force * exponentialFactor;

                if (finalForce <= force/2)
                {
                    finalForce = force/2;
                }
            }           

            bone.MoveRotation(Mathf.LerpAngle(bone.rotation, currentRotation, finalForce * Time.deltaTime));
        }

        public void SetRotation(float newRotation, bool flip)
        {
            if (flip)
            {
                currentRotation = -restRotation + newRotation;
            }
            else
            {
                currentRotation = restRotation + newRotation;
            }
        }
    }
}
