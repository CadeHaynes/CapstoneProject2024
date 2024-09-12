using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
    public class HoseBloodParticles : MonoBehaviour
    {
        [SerializeField] private float BURST_INTERVAL;
        [SerializeField] private float BURST_DURATION;
        [SerializeField] private float BURST_EMISSION;
        [SerializeField] private float BURST_SPEED;
        [SerializeField] private float NORMAL_EMISSION;
        [SerializeField] private float NORMAL_SPEED;
        private ParticleSystem _particleSystem;
        private ParticleSystem.EmissionModule _emission;
        private ParticleSystem.MainModule _main;

        public void Update()
        {
            if ((Time.time % (BURST_INTERVAL + BURST_DURATION)) < BURST_INTERVAL)
            {
                _emission.rateOverTime = NORMAL_EMISSION;
                _main.startSpeed = NORMAL_SPEED;
            }
            else
            {
                _emission.rateOverTime = BURST_EMISSION;
                _main.startSpeed = BURST_SPEED;
            }
        }

        private void _findParticleSystem()
        {
            if (_particleSystem != null) return;
            
            _particleSystem = GetComponent<ParticleSystem>();
            if (_particleSystem == null)
            {
                Debug.LogError("Could not find ParticleSystem in HoseBloodParticles!");
                return;
            }
            _emission = _particleSystem.emission;
            _main = _particleSystem.main;
        }

        public void Start()
        {
            _findParticleSystem();
            transform.rotation = Quaternion.Euler(0.0f, 0.0f, Random.Range(-180.0f, 180.0f));
        }
    }
}
