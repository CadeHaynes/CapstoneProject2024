using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class AudioTriggerFadeOut : MonoBehaviour
{
    public StudioEventEmitter Emitter;
    // Start is called before the first frame update
    void Start()
    {
        Emitter.EventInstance.setVolume(0f);
    }

    void OnTriggerEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            float volume;
            Emitter.EventInstance.getVolume(out volume);
            if (volume != 0f)
            {
                float i = 3;
                while (i > 0)
                {
                    i -= Time.deltaTime;
                    volume = i/3;
                    Emitter.EventInstance.setVolume(volume);
                }
            }
        }
    }
}
