using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeExplosion : MonoBehaviour
{
    [SerializeField] private bool logMessages = false;
    [SerializeField] float fuseTimer = 3;
    [SerializeField] LayerMask playerLayers;
    [SerializeField] GameObject explosion;
    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= fuseTimer)
        {
            Explode();
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if ((playerLayers.value & 1 << col.gameObject.layer) != 0)
        {
            Explode();
        }
    }

    void Explode()
    {
        //explosion prefab would be instantiated here
        if (logMessages) Debug.Log("Boom!");
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
