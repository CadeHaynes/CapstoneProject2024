using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Menu
{
    public class Volume : MonoBehaviour
    {
        public void ChangeVolume(float newVolume)
        {
            PlayerPrefs.SetFloat("volume", newVolume);
            AudioListener.volume = PlayerPrefs.GetFloat("volume");
            Debug.Log(AudioListener.volume);
        }
    }
}
