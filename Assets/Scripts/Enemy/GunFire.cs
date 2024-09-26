using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

namespace Enemy
{
    public class GunFire : MonoBehaviour
    {
        bool isFiring = false;

        [Header("Projectile Properties")]
        [SerializeField] protected GameObject bullet; //sets the projectile to be shot by the enemy
        [SerializeField] int bulletNo; //number of bullets shot (successively, not at the same time)
        [SerializeField] protected Transform barrelPos; //where the bullets come out from
        [SerializeField] float fireRate; //determines how long between each shot (lower = faster)
        [SerializeField] Environment.GunLaserPointer laserPointer; //allows for activation/deactivation of laserPointer
        private float autoShootTimer;
        private bool isPlayer = false;

        [Header("Bullet-Specific Properties")]
        [SerializeField] int spreadNo; //number of bullets shot (same time, not successively)
        [Range(0, 360)]
        [SerializeField] float spreadDegree; //value of spread in degrees - limited between 0-360
        [SerializeField] protected float bulletSpeed; //determines bullet speed
        [SerializeField] bool randBulletSpread = false; //determines if randomized bullet spread is used
        //private Vector2 previousBulletDirection;


        //gunshot sound ref
        [SerializeField] private EventReference gunshotSound;
        public float FireRate
        {
            get
            {
                return fireRate;
            }
        }

        public Environment.GunLaserPointer LaserPointer
        {
            get
            {
                return laserPointer;
            }
        }
        
        public bool IsFiring
        {
            get
            {
                return isFiring;
            }
        }

        void Start()
        {
            autoShootTimer = fireRate;
        }

        public virtual void Fire(Vector3 aimPos)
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
                    Quaternion rotation = Quaternion.Euler(0,0,currentBulletDegree) * barrelPos.rotation;     

                    Vector2 bulletDirection = rotation * Vector2.down;

                    //Fires bullet gameobject at aimed position
                    GameObject bulletClone = Instantiate(bullet, barrelPos.position, barrelPos.rotation);
                    Rigidbody2D bulletRb = bulletClone.GetComponent<Rigidbody2D>();
                    
                    //play sound
                    AudioManager.instance.PlayOneShot(gunshotSound, this.transform.position);

                    if (isPlayer)
                    {
                        //bulletClone.layer = LayerMask.NameToLayer("PlayerProjectile");
                        //bulletClone.GetComponent<BoxCollider2D>().excludeLayers &= ~(1 << LayerMask.NameToLayer("Enemy"));
                        //bulletClone.GetComponent<BoxCollider2D>().includeLayers |= (1 << LayerMask.NameToLayer("Enemy"));
                    }
                    else
                    {
                        //bulletClone.layer = LayerMask.NameToLayer("Enemy");
                    }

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

                    bulletRb.velocity = bulletDirection * finalBulletSpeed;
                }
        }

        public IEnumerator FireAll(Vector3 aimPos) //Calls Fire() for each wave of bullets shot
        {
            isFiring = true;

            Fire(aimPos);

            for (int i = 1; i < bulletNo; i++)
            {
                yield return new WaitForSeconds(0.1f); //Set to a fixed variable at some point for easier adjustment between enemies
                Fire(aimPos);
            }

            isFiring = false;
        }

        public void AutoFire(Vector3 aimPos)
        {
            if (autoShootTimer > 0)
            {
                if (!isFiring)
                {
                    autoShootTimer -= Time.deltaTime;
                }
            }
            else
            {
                isPlayer = true;
                StartCoroutine(FireAll(aimPos));
                autoShootTimer = fireRate;
            }
        }
    }
}