using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Health
{
    public class HoseBloodParticles : BloodParticles
    {
        [SerializeField] private float BURST_INTERVAL;
        [SerializeField] private float BURST_DURATION;
        [SerializeField] private float BURST_EMISSION;
        [SerializeField] private float BURST_SPEED;
        [SerializeField] private float NORMAL_EMISSION;
        [SerializeField] private float NORMAL_SPEED;

        private float StartSpeed
        {
            set
            {
                ParticleSystem.MainModule main = ParticleSystem.main;
                main.startSpeed = value;
            }
        }

        public void Update()
        {
            if ((Time.time % (BURST_INTERVAL + BURST_DURATION)) < BURST_INTERVAL)
                _changeToNormalDrip();
            else
                _changeToSpray();
        }

        public void Start()
        {
            transform.rotation = Quaternion.Euler(0.0f, 0.0f, Random.Range(-180.0f, 180.0f));
        }

        private void _changeToNormalDrip()
        {
            Intensity = NORMAL_EMISSION;
            StartSpeed = NORMAL_SPEED;
        }
        
        private void _changeToSpray()
        {
            Intensity = BURST_EMISSION;
            StartSpeed = BURST_SPEED;
        }
    }
}
