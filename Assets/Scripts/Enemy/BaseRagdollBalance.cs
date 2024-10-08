using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace Enemy
{
    public class BaseRagdollBalance : MonoBehaviour
    {
        public Muscle[] muscles;

        /*
        [Header("Score Variables")]
        [SerializeField] protected EnemyScore enemyScore;
        [SerializeField] protected int killScore;
        */


        [Header("Other Variables - Testing Only")]
        public bool alive = true;
        protected bool initialAlive = true;
        [HideInInspector] public bool flipped;
        protected int index = 0;

        protected float _headRotation = 0;
        protected float _bodyRotation = 0;
        protected float _frontArmRotation = 0;
        protected float _backArmRotation = 0;
        protected float _frontLegRotation = 0;
        protected float _backLegRotation = 0;

        void Start()
        {
            //This allows the Enemy and Scientist to be flipped in editor and still work as expected
            if (gameObject.transform.localScale.x == -1)
            {
                flipped = true;
            }
        }

        void Update()
        {
            foreach (Muscle muscle in muscles)
            {
                /*
                if (muscle.limbGroup == Muscle.Category.Head)
                {
                    muscle.SetRotation(flipped, muscle.limbGroup);
                }
                if (muscle.limbGroup == Muscle.Category.Body)
                {
                    muscle.SetRotation(flipped, Muscle.Category.Body);
                }
                if (muscle.limbGroup == Muscle.Category.FrontArm)
                {
                    muscle.SetRotation(flipped, Muscle.Category.FrontArm);
                }
                if (muscle.limbGroup == Muscle.Category.BackArm)
                {
                    muscle.SetRotation(flipped, Muscle.Category.BackArm);
                }
                if (muscle.limbGroup == Muscle.Category.FrontLeg)
                {
                    muscle.SetRotation(flipped,);
                }
                if (muscle.limbGroup == Muscle.Category.BackLeg)
                {
                    muscle.SetRotation(flipped);
                }
                */

                muscle.SetRotation(flipped, LimbRotation(muscle.limbGroup));

                if (alive)
                {
                    muscle.Activate(true);
                }
                else
                {
                    RagdollDeath(muscle);               
                }
            }
        }

        public virtual void RagdollDeath(Muscle muscle)
        {
            if (initialAlive)
            {
                if (muscle.limbGroup == Muscle.Category.Body)
                {
                    muscle.bone.gameObject.layer = LayerMask.NameToLayer("Interactable");
                }
                else
                {
                    Collider2D col = muscle.bone.GetComponent<BoxCollider2D>();

                    Physics2D.IgnoreCollision(col, muscles[0].bone.GetComponent<BoxCollider2D>());
                }

                if (muscle.bone.freezeRotation)
                {
                    muscle.bone.freezeRotation = false;
                }

                muscle.bone.mass = 1;
                muscle.bone.gravityScale = 4;

                if (muscle == muscles[muscles.Length - 1])
                {
                    /*
                    if (enemyScore)
                    {
                        enemyScore.AddScore(killScore);
                    }
                    */

                    initialAlive = false;
                }
            }
        }

        public float LimbRotation(Muscle.Category category)
        {
            if (category == Muscle.Category.Head)
            {
                return _headRotation;
            }
            if (category == Muscle.Category.Body)
            {
                return _bodyRotation;
            }
            if (category == Muscle.Category.FrontArm)
            {
                return _frontArmRotation;
            }
            if (category == Muscle.Category.BackArm)
            {
                return _backArmRotation;
            }
            if (category == Muscle.Category.FrontLeg)
            {
                return _frontLegRotation;
            }
            if (category == Muscle.Category.BackLeg)
            {
                return _backLegRotation;
            }

            return 0;
        }

        public void LimbRotation(Muscle.Category category, float value)
        {
            if (category == Muscle.Category.Head)
            {
                _headRotation = value;
            }
            if (category == Muscle.Category.Body)
            {
                _bodyRotation = value;
            }
            if (category == Muscle.Category.FrontArm)
            {
                _frontArmRotation = value;
            }
            if (category == Muscle.Category.BackArm)
            {
                _backArmRotation = value;
            }
            if (category == Muscle.Category.FrontLeg)
            {
                _frontLegRotation = value;
            }
            if (category == Muscle.Category.BackLeg)
            {
                _backLegRotation = value;
            }
        }

        public void AnimateMuscle(ResearcherAnimEventParameters parameters)
        {
            if (parameters.category.Count == parameters.rotation.Count)
            {
                for (int i = 0; i < parameters.category.Count; i++)
                {
                    if (parameters.category[i] == Muscle.Category.FrontLeg || parameters.category[i] == Muscle.Category.BackLeg)
                    {
                        if (!flipped)
                        {
                            LimbRotation(parameters.category[i], parameters.rotation[i]);
                        }
                        else
                        {
                            LimbRotation(parameters.category[i], -parameters.rotation[i]);
                        }
                        AlterForce(parameters.category[i], parameters.force);
                    }
                }
            }
        }

        public void AlterForce(Muscle.Category category, float value)
        {
            foreach (Muscle muscle in muscles)
            {
                if (muscle.limbGroup == category)
                {
                    muscle.force = value;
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
        
        public void Activate(bool useLerp)
        {
            float finalForce = force;

            //This useLerp statement is mainly for the enemies - it makes aiming steadier by slowing down as the rotation meets the target.
            if (useLerp && (limbGroup == Category.FrontArm || limbGroup == Category.BackArm))
            {
                float angleDifference = Mathf.Abs(Mathf.DeltaAngle(bone.rotation, currentRotation));
                
                float lerpFactor = angleDifference >= 180 ? 1f: Mathf.Clamp01(angleDifference / 180f);
                finalForce = force * lerpFactor;

                if (finalForce <= force/3)
                {
                    finalForce = force/3;
                }

                if (angleDifference <= 1 & angleDifference >= -1)
                {
                    finalForce = 0;
                }
            }

            if (finalForce != 0)
            {
                bone.MoveRotation(Mathf.LerpAngle(bone.rotation, currentRotation, finalForce * Time.deltaTime));
            }
            else
            {
                bone.velocity = Vector2.zero;
            }
        }

        public void SetRotation(bool flip, float limbRotation)
        {
            if (flip)
            {
                currentRotation = -restRotation + limbRotation;
            }
            else
            {
                currentRotation = restRotation + limbRotation;
            }
        }

        public void UpdateArmRotation(float rotation)
        {
            restRotation = rotation;
        }
    }
}
