using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
    public class BloodParticles : MonoBehaviour
    {
        private float _severity;
        private float _maxSeverity = 200.0f;
        private ParticleSystem _particleSystem;
        private ParticleSystem.EmissionModule _emission;

        public float Severity {
            get { return _severity; }
            set
            {
                _findParticleSystem();
                
                _severity = value;
                if (_severity > 1.0f) _severity = 1.0f;
                if (_severity < 0.0f) _severity = 0.0f;
                if (_particleSystem == null) return;
                
                _emission.rateOverTime = _severity * _maxSeverity;
            }
        }

        private void _findParticleSystem()
        {
            if (_particleSystem != null) return;
            
            _particleSystem = GetComponent<ParticleSystem>();
            if (_particleSystem == null)
            {
                Debug.LogError("Could not find ParticleSystem in BloodParticles!");
                return;
            }
            _emission = _particleSystem.emission;
            Severity = 1.0f;
        }

        public void Start()
        {
            _findParticleSystem();
        }
    }
}