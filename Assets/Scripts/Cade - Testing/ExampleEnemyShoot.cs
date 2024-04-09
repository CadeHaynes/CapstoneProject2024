using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace Cade.Enemy
{
    public class ExampleEnemyShoot : MonoBehaviour
    {
        Vector3 aimPos; //stores the co-ordinate where the enemy is aiming
        float shotTimer; //stores time between shots
        float windTimer; //stores time between windup and shot
        float cooldownTimer; //stores time between cooldown
        bool aimActive;

        [SerializeField] GameObject player;
        [SerializeField] float range; //determines how far the enemy can see + shoot
        [SerializeField] float fireRate; //determines how long between each shot (lower = faster)
        [SerializeField] float windUp; //determines how long the wind up is on each shot
        [SerializeField] float bulletSpeed; //determines bullet speed
        [SerializeField] float cooldown; //determines time between active/inactive
        [SerializeField] LayerMask layerMaskIgnore; //determines layers to ignore for raycasting (currently just the enemy-exclusive layer)
        [SerializeField] LayerMask layerMaskTarget; //determines layers to target (currently just player & bodypart layers)
        [SerializeField] GameObject bullet; //sets the projectile to be shot by the enemy

        void Start()
        {
            shotTimer = fireRate;
            windTimer = windUp;
        }

        void Update()
        {
            aimActive = true;

            //Increments cooldownTimer if it is set.
            //Sets aimActive to false.
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
                aimActive = false;
                return;
            }

            Vector3 mousePos = player.transform.position; //This is an outdated name, functionally, it is playerPos
            RaycastHit hit;

            //Aiming & Shooting Code
            if (shotTimer > 0 
                && Vector3.Distance(mousePos, transform.position) <= range //This may be redundant due to raycast range
                && Physics.Raycast(transform.position, new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y), out hit, range, ~layerMaskIgnore))
            {
                //Checks if the raycast collided with an object of the target layers (this should only be the layers exclusive to the player and their body parts)
                int colLayer = hit.collider.gameObject.layer;
                if ((layerMaskTarget & (1 << colLayer)) != 0)
                {
                    Debug.Log("Aiming");
                
                    //tracks the mouse's position and increments shotTimer
                    aimPos = mousePos; 
                    shotTimer -= Time.deltaTime;
                }
                else
                {
                    Debug.Log("Line of sight blocked by: " + hit.collider);

                    //Resets shotTimer when line of sight is blocked
                    shotTimer = fireRate;
                    aimActive = false;

                    //Exits if statement if line of sight is blocked
                    return;
                }                
            }
            else if (windTimer > 0
                    && shotTimer <= 0)
                {
                    Debug.Log("Winding UP!");

                    //sets aim direction to the position last aimed at and increments windTimer
                    aimPos = AimDirection(transform.position, aimPos);
                    windTimer -= Time.deltaTime;
                }
            else if (shotTimer <= 0
                    && windTimer <= 0)
                {
                    Debug.Log("Fire!");

                    //Fires bullet gameobject at aimed position (Note: this is currently using exampleBullet which isnt a prefab, so setactive is required)
                    GameObject bulletClone = Instantiate(bullet, transform.position, transform.rotation);
                    bulletClone.SetActive(true);
                    Rigidbody bulletRb = bulletClone.GetComponent<Rigidbody>();
                    Vector3 vec = new Vector3(1,1,0);
                    bulletRb.velocity = (aimPos - transform.position).normalized * bulletSpeed;


                    //Resets timers
                    shotTimer = fireRate;
                    windTimer = windUp;
                    cooldownTimer = cooldown;
                }
            else
            {
                Debug.Log("Target is out of range!");

                //Resets shotTimer when target is out of range
                shotTimer = fireRate;
                aimActive = false;
            }
        }

        Vector3 AimDirection(Vector3 enemyPos, Vector3 targetPos)
        {
            return enemyPos + (targetPos - enemyPos).normalized * range;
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

            Gizmos.DrawLine(transform.position, aimPos);
        }
    }
}