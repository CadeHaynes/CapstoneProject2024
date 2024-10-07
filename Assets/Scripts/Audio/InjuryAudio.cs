using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class InjuryAudio : MonoBehaviour
{
    //Audio Lists
    [SerializeField] private EventReference[] InjurySounds, DismemberSounds;
    public void Injure(int injuryResult)
    {
        switch (injuryResult)
        {
            case 0:
                break;
            case 1:
                AudioManager.instance.PlayOneShot(InjurySounds[Random.Range(0,InjurySounds.Length)], this.transform.position);
                break;
            case 2:
                AudioManager.instance.PlayOneShot(DismemberSounds[Random.Range(0,DismemberSounds.Length)], this.transform.position);
                break;
            default:
                Debug.LogError("Unknown return value " + injuryResult + " for BodySprite::Injure() in BodyInjuries!");
                break;
        }
    }
}
