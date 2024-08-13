using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyShoot : MonoBehaviour
    {
        Vector3 aimPos; //stores the co-ordinate where the enemy is aiming
        float shotTimer; //stores time between shots
        float windTimer; //stores time between windup and shot
        float cooldownTimer; //stores time between cooldown
        bool aimActive; //Mainly used for Gizmo visualisation
        //bool isFiring; //controls whether main loop runs if the enemy is firing

        [Header("Enemy Properties")]
        protected GameObject target;
        [SerializeField] protected bool logMessages = false;
        [SerializeField] protected EnemyRagdollBalance balancer; //reference to the enemyragdollbalance class on ragdoll enemies
        [SerializeField] protected float range; //determines how far the enemy can see + shoot
        //[SerializeField] float fireRate; //determines how long between each shot (lower = faster)
        [SerializeField] float windUp; //determines how long the wind up is on each shot        
        [SerializeField] float cooldown; //determines time between active/inactive
        //[SerializeField] Environment.GunLaserPointer laserPointer; //allows for activation/deactivation of laserPointer
        [SerializeField] GameObject gun;
        [SerializeField] private Transform gunHand;
        GunFire fire;

        [Header("Layer Mask Properties - For Targeting")]
        [SerializeField] LayerMask layerMaskIgnore; //determines layers to ignore for raycasting (currently just the enemy-exclusive layer)
        [SerializeField] LayerMask layerMaskTarget; //determines layers to target (currently just player & bodypart layers)
        
        /*[Header("Projectile Properties")]
        [SerializeField] protected GameObject bullet; //sets the projectile to be shot by the enemy
        [SerializeField] int bulletNo; //number of bullets shot (successively, not at the same time)
        [SerializeField] protected Transform barrelPos; //where the bullets come out from

        [Header("Bullet-Specific Properties")]
        [SerializeField] int spreadNo; //number of bullets shot (same time, not successively)
        [Range(0, 360)]
        [SerializeField] float spreadDegree; //value of spread in degrees - limited between 0-360
        [SerializeField] protected float bulletSpeed; //determines bullet speed
        [SerializeField] bool randBulletSpread = false; //determines if randomized bullet spread is used*/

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
                aimActive = true;

                if (target == null)
                {
                    return;
                }

                //Disables Aim-Visualisation for Gizmos if firing
                if (fire.IsFiring)
                {
                    aimActive = false;
                    return;
                }

                //Increments cooldownTimer if it is set.
                //Sets aimActive to false.
                if (cooldownTimer > 0)
                {
                    cooldownTimer -= Time.deltaTime;
                    aimActive = false;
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
                        aimActive = false;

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
                    aimActive = false;

                    AdjustRagdoll(0);
                    fire.LaserPointer.TurnOff();
                }
            }
        }

        Vector3 AimDirection(Vector3 enemyPos, Vector3 targetPos)
        {
            return enemyPos + (targetPos - enemyPos).normalized * range;
        }

        /*public virtual void Fire() //Fires a group of bullets at once
        {
            float bulletDegree = spreadDegree / (spreadNo - 1);
                    
            for (int i = 0; i < spreadNo; i++)
            {
                float currentBulletDegree;

                if (spreadNo <= 1 || randBulletSpread) //Uses randomness to determine 1-spread guns (a 1-spread gun with 0 degree will have no random spread). Uses fixed spread to determine 2+ spread guns
                {
                    currentBulletDegree = Random.Range(-spreadDegree / 2, spreadDegree / 2);
                }
                else
                {
                    currentBulletDegree = -spreadDegree / 2 + bulletDegree * i;
                }

                //Sets direction of the bullets
                Quaternion rotation = Quaternion.LookRotation(aimPos - transform.position);     

                Vector2 bulletDirection = rotation * Quaternion.Euler(currentBulletDegree, 0, 0) * Vector3.forward;

                //Fires bullet gameobject at aimed position (Note: this is currently using exampleBullet which isnt a prefab, so setactive is required)
                GameObject bulletClone = Instantiate(bullet, barrelPos.position, Quaternion.identity);
                //bulletClone.SetActive(true);
                Rigidbody2D bulletRb = bulletClone.GetComponent<Rigidbody2D>();

                //randomizes the bullet spread by 10% if randBulletSpread is enabled
                float finalBulletSpeed;
                if (randBulletSpread)
                {
                    finalBulletSpeed = Random.Range(bulletSpeed * 0.9f, bulletSpeed * 1.1f);
                }
                else
                {
                    finalBulletSpeed = bulletSpeed;
                }

                bulletRb.velocity = bulletDirection.normalized * finalBulletSpeed;
            }
        }*/

        /*IEnumerator FireAll() //Calls Fire() for each wave of bullets shot
        {
            isFiring = true;

            Fire();

            for (int i = 1; i < bulletNo; i++)
            {
                yield return new WaitForSeconds(0.1f); //Set to a fixed variable at some point for easier adjustment between enemies
                Fire();
            }

            isFiring = false;
        }*/

        void AdjustRagdoll(float angle)
        {
            balancer._testFrontArmRotation = angle + transform.rotation.z;
            balancer._testBackArmRotation = angle + transform.rotation.z;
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
            
            //Debug.Log(transform.parent.localScale);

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

            balancer._testFrontArmRotation = angle + transform.rotation.z;
            balancer._testBackArmRotation = angle + transform.rotation.z;
        }

        void OnDrawGizmos()
        {
            if (aimActive)
            {
                Gizmos.color = Color.red;
            }
            else
            {
                Gizmos.color = Color.clear;
            }

            //Gizmos.DrawLine(transform.position, aimPos);
        }
    }
}