using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class BeginChase : MonoBehaviour
{
    [SerializeField] private GameObject _giantist;
    [SerializeField] private Transform _newTarget;
    [SerializeField] private float _newCamSize;
    [SerializeField] private float _transitionSpeed;
    [SerializeField] StudioEventEmitter Emitter;
    // Start is called before the first frame update
    void Start()
    {
        Emitter.EventInstance.setVolume(0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _giantist.SetActive(true);
        PlayerCamera cam = Camera.main.GetComponent<PlayerCamera>();
        cam.ChangeTarget(_newTarget, _newCamSize, _transitionSpeed, 0);
        cam.DisableSlowMo();

        if(collision.gameObject.tag == "Player")
        {
            float volume;
            Emitter.EventInstance.getVolume(out volume);
            if (volume == 0f)
            {
                float i = 0;
                while (i < 5)
                {
                    i += Time.deltaTime;
                    volume = i/5;
                    Emitter.EventInstance.setVolume(volume);
                }
            }
        }
    }
}
