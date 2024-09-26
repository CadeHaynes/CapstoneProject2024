using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Health
{
    public class BloodParticles : MonoBehaviour
    {
        private ParticleSystem _particleSystem;

        protected ParticleSystem ParticleSystem {
            get
            {
                if (_particleSystem != null) return _particleSystem;

                _particleSystem = GetComponent<ParticleSystem>();
                if (_particleSystem == null)
                {
                    Debug.LogError("Could not find ParticleSystem in BloodParticles!");
                    return null;
                }

                return _particleSystem;
            }
        }

        public float Intensity {
            set
            {
                ParticleSystem.EmissionModule emission = ParticleSystem.emission;
                emission.rateOverTime = value;
            }
        }
    }
}