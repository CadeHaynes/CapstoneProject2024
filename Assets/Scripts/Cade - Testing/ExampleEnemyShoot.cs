using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

/*
This is example Enemy Shooting code, where the enemy will aim at the mouse for a few seconds, lock the aimed position, then "fire" (just debug message for now)
*/
namespace Cade.Testing
{
    public class ExampleEnemyShoot : MonoBehaviour
    {
        Vector2 aimPos; //stores the co-ordinate where the enemy is aiming
        float shotTimer; //stores time between shots
        float windTimer; //stores time between windup and shot
        float cooldownTimer; //stores time between cooldown
        bool aimActive;

        [SerializeField] GameObject player;
        [SerializeField] float range; //determines how far the enemy can see + shoot
        [SerializeField] float fireRate; //determines how long between each shot (lower = faster)
        [SerializeField] float windUp; //determines how long the wind up is on each shot
        [SerializeField] float cooldown; //determines time between active/inactive
        [SerializeField] LayerMask layerMask;

        void Start()
        {
            shotTimer = fireRate;
            windTimer = windUp;
            //layer = 1 << LayerMask.NameToLayer("Enemy") | LayerMask.NameToLayer("Player") | LayerMask.NameToLayer("BodyParts");
            //Debug.Log(layer);
        }

        void Update()
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
                aimActive = false;
                return;
            }

            Vector3 mousePos = player.transform.position;
            //Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //This will need to be updated with new input manager when not used in an example
            RaycastHit hit;

            if (Vector2.Distance(mousePos, transform.position) <= range && !Physics.Raycast(transform.position, new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y), range, ~layerMask))
            {
                aimActive = true;

                if (shotTimer > 0)
                {
                    Debug.Log("Aiming");
                    //tracks the mouse's position and increments shotTimer
                    aimPos = mousePos; 

                    shotTimer -= Time.deltaTime;
                }
                else if (windTimer > 0)
                {
                    Debug.Log("Winding UP!");
                    //sets aim direction and increments windTimer
                    aimPos = AimDirection(transform.position, aimPos);

                    windTimer -= Time.deltaTime;
                }
                else
                {
                    Debug.Log("Fire!");

                    //Resets timers
                    shotTimer = fireRate;
                    windTimer = windUp;
                    cooldownTimer = cooldown;
                }
            }
            else
            {
                shotTimer = fireRate; //Resets the shotTimer when mouse isn't in range
                aimActive = false;
                if (Physics.Raycast(transform.position, new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y), out hit, range, ~layerMask))
                {
                    Debug.Log(hit.collider);
                }
            }
        }

        Vector2 AimDirection(Vector2 enemyPos, Vector2 targetPos)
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
                Gizmos.color = Color.white;

                Vector3 mousePos = player.transform.position;

                Gizmos.DrawRay(transform.position, new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y));
            }

            Gizmos.DrawLine(transform.position, aimPos);
        }
    }
}