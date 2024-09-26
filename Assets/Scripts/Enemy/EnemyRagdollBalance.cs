using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

namespace Enemy
{
    public class EnemyRagdollBalance : BaseRagdollBalance
    {
        [Header("Manual Gun Assignment Variables")]
        [SerializeField] EnemyGunAssign gunAssign;
        [SerializeField] GunChoice gunChoice = GunChoice.Pistol;

        [Header("Item Drop Variables - Not needed if using Manual Gun Assignment")]
        [SerializeField] GameObject drop;
        [SerializeField] GameObject heldByRagdoll;

        void Start()
        {            
            if (gunAssign)
            {
                heldByRagdoll = gunAssign.EquipGun(gunChoice, transform.Find("Body/FrontUpperArm/FrontLowerArm/FrontHand"));
                heldByRagdoll.GetComponent<BoxCollider2D>().excludeLayers |= (1 << LayerMask.NameToLayer("Enemy"));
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
                    }
                }
            }
        }

        public override void RagdollDeath(Muscle muscle)
        {
            if (drop && heldByRagdoll && heldByRagdoll.activeSelf)
            {
                heldByRagdoll.SetActive(false);
                Instantiate(drop, heldByRagdoll.transform.position, heldByRagdoll.transform.rotation);
            }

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
                muscle.bone.gravityScale = 1;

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
    }
}
