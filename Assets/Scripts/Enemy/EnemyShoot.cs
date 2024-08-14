using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Enemy
{
    public class EnemyShoot : MonoBehaviour
    {
        Vector3 aimPos; //stores the co-ordinate where the enemy is aiming
        float shotTimer; //stores time between shots
        float windTimer; //stores time between windup and shot
        float cooldownTimer; //stores time between cooldown

        [Header("Enemy Properties")]
        protected GameObject target;
        [SerializeField] protected bool logMessages = false;
        [SerializeField] protected EnemyRagdollBalance balancer; //reference to the enemyragdollbalance class on ragdoll enemies
        [SerializeField] protected float range; //determines how far the enemy can see + shoot
        [SerializeField] float windUp; //determines how long the wind up is on each shot        
        [SerializeField] float cooldown; //determines time between active/inactive
        [SerializeField] GameObject gun;
        [SerializeField] private Transform gunHand;
        GunFire fire;

        [Header("Layer Mask Properties - For Targeting")]
        [SerializeField] LayerMask layerMaskIgnore; //determines layers to ignore for raycasting (currently just the enemy-exclusive layer)
        [SerializeField] LayerMask layerMaskTarget; //determines layers to target (currently just player & bodypart layers)

        void Start()
        {
            if (gun && gun.GetComponent<GunFire>())
            {
                fire = gun.GetComponent<GunFire>();
                shotTimer = fire.FireRate;
            }
            windTimer = windUp;
            target = GameObject.Find("Player/Ragdoll");
            if (target == null)
            {
                Debug.LogError("EnemyShoot could not find Player/Ragdoll!");
                return;
            }
        }

        void Update()
        {
            if (!gun && gunHand.childCount != 0 )
            {
                for (int i = 0; i < gunHand.childCount; i++)
                {
                    if (gunHand.GetChild(i).GetComponent<GunFire>())
                    {
                        gun = gunHand.GetChild(i).gameObject;
                        fire = gun.GetComponent<GunFire>();
                        shotTimer = fire.FireRate;
                        break;
                    }
                }
            }

            if (gun && gun.activeSelf)
            {
                if (target == null)
                {
                    return;
                }

                //Increments cooldownTimer if it is set.
                if (cooldownTimer > 0)
                {
                    cooldownTimer -= Time.deltaTime;
                    return;
                }

                Vector3 mousePos = target.transform.position; //This is an outdated name, functionally, mousePos is the Target's Position
                RaycastHit2D hit = Physics2D.Raycast(transform.position, new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y), range, ~layerMaskIgnore);

                //Aiming & Shooting Code
                if (shotTimer > 0 
                    && Vector3.Distance(mousePos, transform.position) <= range //This may be redundant due to raycast range
                    && hit) //Effectively, this checks if the enemy has line of sight on the target and is ready to shoot
                {
                    //Checks if the raycast collided with an object of the target layers (this should only be the layers exclusive to the player and their body parts)
                    int colLayer = hit.collider.gameObject.layer;
                    if ((layerMaskTarget & (1 << colLayer)) != 0)
                    {
                        if (logMessages) Debug.Log("Aiming");

                        //tracks the target's position and increments shotTimer
                        aimPos = mousePos;
                        shotTimer -= Time.deltaTime;
                        
                        //adjusts ragdoll arm rotation based on aimpos
                        AdjustRagdoll(transform.position, aimPos);
                        fire.LaserPointer.TurnOn();
                    }
                    else
                    {
                        if (logMessages) Debug.Log("Line of sight blocked by: " + hit.collider);

                        //Resets shotTimer when line of sight is blocked
                        shotTimer = fire.FireRate;

                        AdjustRagdoll(0);
                        fire.LaserPointer.TurnOff();

                        //Exits if statement if line of sight is blocked
                        return;
                    }                
                }
                else if (windTimer > 0
                        && shotTimer <= 0)
                    {
                        if (logMessages) Debug.Log("Winding UP!");

                        //sets aim direction to the position last aimed at and increments windTimer
                        aimPos = AimDirection(transform.position, aimPos);
                        windTimer -= Time.deltaTime;
                    }
                else if (shotTimer <= 0
                        && windTimer <= 0)
                    {
                        if (logMessages) Debug.Log("Fire!");

                        StartCoroutine(fire.FireAll(aimPos));

                        //Resets timers
                        shotTimer = fire.FireRate;
                        windTimer = windUp;
                        cooldownTimer = cooldown;
                    }
                else
                {
                    if (logMessages) Debug.Log("Target is out of range!");

                    //Resets shotTimer when target is out of range
                    shotTimer = fire.FireRate;

                    AdjustRagdoll(0);
                    fire.LaserPointer.TurnOff();
                }
            }
        }

        Vector3 AimDirection(Vector3 enemyPos, Vector3 targetPos)
        {
            return enemyPos + (targetPos - enemyPos).normalized * range;
        }

        void AdjustRagdoll(float angle)
        {
            balancer.LimbRotation(Muscle.Category.FrontArm, angle + transform.rotation.z);
            balancer.LimbRotation(Muscle.Category.BackArm, angle + transform.rotation.z);
        }

        void AdjustRagdoll(Vector3 selfPos, Vector3 targetPos)
        {
            Vector3 direction = targetPos - selfPos;
            float angle = Quaternion.Angle(transform.rotation, Quaternion.Euler(transform.up));

            if (targetPos.x < selfPos.x) //if target is to left of self
            {
                angle *= 1;
                angle += -Vector3.Angle(direction, -transform.up);
            }
            else //if target is to right of self
            {
                angle *= -1;
                angle += Vector3.Angle(direction, -transform.up);
            }

            if (targetPos.x > selfPos.x && transform.localScale.x != 1f)
            {
                transform.localScale = new Vector3(1, 1, 1);
                balancer.flipped = false;
            }

            if (targetPos.x < selfPos.x && transform.localScale.x != -1f)
            {
                transform.localScale = new Vector3(-1, 1, 1);
                balancer.flipped = true;
            }

            balancer.LimbRotation(Muscle.Category.FrontArm, angle + transform.rotation.z);
            balancer.LimbRotation(Muscle.Category.BackArm, angle + transform.rotation.z);
        }
    }
}