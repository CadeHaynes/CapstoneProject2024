using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

namespace Cade.Enemy
{
    public class EnemyRagdollBalance : MonoBehaviour
    {
        public Muscle[] muscles;

        [Header("Manual Gun Assignment Variables")]
        [SerializeField] EnemyGunAssign gunAssign;
        [SerializeField] GunChoice gunChoice = GunChoice.Pistol;

        [Header("Item Drop Variables - Not needed if using Manual Gun Assignment")]
        [SerializeField] GameObject drop;
        [SerializeField] GameObject heldByRagdoll;

        [Header("Score Variables")]
        [SerializeField] EnemyScore enemyScore;
        [SerializeField] int killScore;
        
        //[Header("Limb Rotation Variables - Testing Only")]
        //testing only
        [HideInInspector] public float _testHeadRotation;
        [HideInInspector] public float _testBodyRotation;
        [HideInInspector] public float _testFrontArmRotation;
        [HideInInspector] public float _testBackArmRotation;
        [HideInInspector] public float _testFrontLegRotation;
        [HideInInspector] public float _testBackLegRotation;
        //public float _testForce = 200f;

        [Header("Other Variables - Testing Only")]
        public bool alive = true;
        bool initialAlive = true;
        [HideInInspector] public bool flipped;
        int index = 0;

        void Start()
        {
            if (gunAssign)
            {
                //gunAssign.EquipGun(drop, transform.Find("Enemy_Body/Enemy_UpperArm/Enemy_LowerArm/Enemy_Hand"));
                heldByRagdoll = gunAssign.EquipGun(gunChoice, transform.Find("Enemy_Body/Enemy_UpperArm/Enemy_LowerArm/Enemy_Hand"));
                //heldByRagdoll = transform.Find("Enemy_Body/Enemy_UpperArm/Enemy_LowerArm/Enemy_Hand").GetChild(0).gameObject;
                heldByRagdoll.GetComponent<BoxCollider2D>().excludeLayers |= (1 << LayerMask.NameToLayer("Enemy"));
                //heldByRagdoll.GetComponent<Rigidbody2D>().mass = 0.5f;
                //heldByRagdoll.GetComponent<Rigidbody2D>().gravityScale = 0.5f;
                var gun = gunAssign.GunObject(gunChoice);

                if (!drop && gun)
                {
                    drop = gun;
                }

                foreach (Muscle muscle in muscles)
                {
                    //int index = 0;

                    if (muscle.limbGroup == Muscle.Category.FrontArm || muscle.limbGroup == Muscle.Category.BackArm)
                    {
                        muscle.UpdateArmRotation(gunAssign.gunList.FindRotationsInList(gun.name)[index]);

                        index += 1;
                        //print(index);
                    }
                }
            }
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
                //muscle.SetRotation(0, flipped);

                if (alive)
                {
                    //muscle.force = _testForce;

                    muscle.Activate();
                }
                else
                {
                    if (drop && heldByRagdoll && heldByRagdoll.activeSelf)
                    {
                        heldByRagdoll.SetActive(false);
                        Instantiate(drop, heldByRagdoll.transform.position, heldByRagdoll.transform.rotation);
                    }

                    if (initialAlive)
                    {
                        //print(muscle.bone + ", " + muscle.bone.mass);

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

                        //muscle.bone.mass /= muscles.Length;

                        if (muscle == muscles[muscles.Length - 1])
                        {
                            if (enemyScore)
                            {
                                enemyScore.AddScore(killScore);
                            }

                            initialAlive = false;
                        }
                    }                    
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
                float angleDifference = Mathf.Abs(Mathf.DeltaAngle(bone.rotation, currentRotation));
                float lerpFactor = angleDifference >= 180 ? 1f: Mathf.Clamp01(angleDifference / 180f);
                finalForce = force * lerpFactor;
    
                //float exponentialFactor = Mathf.Pow(2, -angleDifference);
                //finalForce = force * exponentialFactor;

                Debug.Log(force + ", " + finalForce);

                if (finalForce <= force/2)
                {
                    //finalForce = force/2;
                }
            }           

            Debug.Log(force + ", " + finalForce);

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

        public void UpdateArmRotation(float rotation)
        {
            restRotation = rotation;
        }
    }
}
