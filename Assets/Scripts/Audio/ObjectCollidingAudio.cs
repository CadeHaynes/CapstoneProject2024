using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class ObjectCollidingAudio : MonoBehaviour
{
    private enum ObjectType{
        Small,
        Medium,
        Large
    };
    [SerializeField] ObjectType objectType;
    [SerializeField] private bool TestSound, CanPlay;
    [SerializeField] private EventReference[] SmallSounds, MediumSounds, LargeSounds;

    // Update is called once per frame
    void Update()
    {
        if (TestSound)
        {
            SendSound(new Vector2(0,0));
            TestSound = false;
        }   
    }

    void OnCollisionEnter2d(Collision2D collision)
    {
        if(CanPlay)
        {
            SendSound(collision.relativeVelocity);
        }
    }

    void SendSound(Vector2 velocity)
    {
        ObjectType objType = objectType;
        switch (objType)
        {
            case ObjectType.Small:
                AudioManager.instance.PlayOneShot(SmallSounds[Random.Range(0,SmallSounds.Length)], this.transform.position);
                break;
            case ObjectType.Medium:
                AudioManager.instance.PlayOneShot(MediumSounds[Random.Range(0,MediumSounds.Length)], this.transform.position);
                break;
            case ObjectType.Large:
                AudioManager.instance.PlayOneShot(LargeSounds[Random.Range(0,LargeSounds.Length)], this.transform.position);
                break;
            default:
                Debug.LogError("Object Not Given ObjectType");
                break;
        }
        StartCoroutine(SoundCooldown());
    }

    IEnumerator SoundCooldown()
    {
        CanPlay = false;
        yield return new WaitForSeconds(0.2f);
        CanPlay = true;
    }
}