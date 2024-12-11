using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

namespace Giantist
{
    public class GiantistDeath : MonoBehaviour
    {
        [SerializeField] private GameObject _bloodParticles;
        [SerializeField] private int _numberOfParticles;
        [SerializeField] private GameObject _bodyParts;
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _player;
        [SerializeField] StudioEventEmitter Emitter;

        
        public void KillGiantist()
        {
            foreach (Transform child in _bodyParts.GetComponentInChildren<Transform>())
            {
                child.gameObject.SetActive(true);
                child.SetParent(null);
                float angle = 45 * Random.Range(0, 8);
                child.GetComponent<Rigidbody2D>().AddForce(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 20, ForceMode2D.Impulse);
            }
            for (int i = 0; i < _numberOfParticles; i++)
            {
                Vector2 offset = new Vector2(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));
                GameObject particle = Instantiate(_bloodParticles, _spawnPoint.position, Quaternion.identity);
                particle.transform.localScale = Vector3.one;
            }

            Camera.main.GetComponent<PlayerCamera>().ChangeTarget(_player, 5, 0.1f, 1);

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
            Destroy(Emitter);
            Destroy(gameObject);
        }
    }
}
