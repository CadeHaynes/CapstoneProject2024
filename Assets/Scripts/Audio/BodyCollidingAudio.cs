using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class BodyCollidingAudio : MonoBehaviour
{
    //Audio Lists
    [SerializeField] private EventReference[] BaseCollisionSounds, ExtraCollisionSounds;

    public void GetCollision(float severity)
    {
        if (severity < 2)
        {
            return;
        }
        if (severity <= 10)
        {
            AudioManager.instance.PlayOneShot(BaseCollisionSounds[Random.Range(0,BaseCollisionSounds.Length)], this.transform.position);
            return;
        }
        if (severity > 10)
        {
            AudioManager.instance.PlayOneShot(BaseCollisionSounds[Random.Range(0,BaseCollisionSounds.Length)], this.transform.position);
            return;
        }
    }
}
