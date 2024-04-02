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

        [SerializeField] float range; //determines how far the enemy can see + shoot
        [SerializeField] float fireRate; //determines how long between each shot (lower = faster)
        [SerializeField] float windUp; //determines how long the wind up is on each shot
        [SerializeField] float cooldown; //determines time between active/inactive
        [SerializeField] int layer;

        void Start()
        {
            shotTimer = fireRate;
            windTimer = windUp;
        }

        void Update()
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
                aimActive = false;
                return;
            }

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //This will need to be updated with new input manager when not used in an example
            layer = 1 << 3;

            if (Vector2.Distance(mousePos, transform.position) <= range && !Physics.Raycast(transform.position, new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y), range, ~layer))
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
                Gizmos.color = Color.clear;
            }

            Gizmos.DrawLine(transform.position, aimPos);
        }
    }
}