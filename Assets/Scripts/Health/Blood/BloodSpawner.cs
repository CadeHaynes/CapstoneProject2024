using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Health
{
	public class BloodSpawner : MonoBehaviour
	{
		[SerializeField] private GameObject _bloodStandardPrefab;
		[SerializeField] private GameObject _bloodContinuousPrefab;
		[SerializeField] private GameObject _bloodTricklePrefab;
		[SerializeField] private GameObject _bloodHosePrefab;
		[SerializeField] private GameObject[] _bloodSplatPrefabs;
		[SerializeField] private float BLOOD_SPLAT_SPREAD_DISTANCE;
		
		private ParticleSystem _bloodTrickle;
		private GameObject _hoseParticles;

		public void Start()
		{
			GameObject bloodTrickleObject = Instantiate(_bloodTricklePrefab, transform);
			if (bloodTrickleObject == null)
			{
				Debug.LogError("Could not instantiate bloodTrickleObject in PlayerHealthEffects!");
				return;
			}
			_bloodTrickle = bloodTrickleObject.GetComponent<ParticleSystem>();
			if (_bloodTrickle == null)
			{
				Debug.LogError("Could not find ParticleSystem component of bloodTrickleObject!");
				return;
			}
			SetBloodTrickle(0.0f);
		}

		public void SprayBlood(float severity)
		{
			GameObject blood = Instantiate(_bloodStandardPrefab, transform);
			BloodParticles bloodParticles = blood.GetComponent<BloodParticles>();
			if (bloodParticles != null)
			{
				bloodParticles.Intensity = severity;
			}
		}

		public void SprayContinuousBlood()
		{
			Instantiate(_bloodContinuousPrefab, transform);
		}

		public void SetBloodTrickle(float intensity)
		{
			var em = _bloodTrickle.emission;
			em.rateOverTime = intensity;
		}

		public void StartHoseBloodTrickle()
		{
			if (_hoseParticles == null)
				_hoseParticles = Instantiate(_bloodHosePrefab, transform);
		}

		public void BloodSplat(int number)
		{
			Vector2[] positions = new Vector2[number];
			
			if (number == 1)
			{
				positions[0] = transform.position;
			}
			else
			{
				float tau = Mathf.PI * 2.0f;
				float firstAngle = Random.Range(0.0f, tau);
				for (int i = 0; i < number; i++)
				{
					float angle = firstAngle + (tau / number);
					if (angle >= tau) angle -= tau;
					
					positions[i] = new Vector2(
						transform.position.x + (BLOOD_SPLAT_SPREAD_DISTANCE * Mathf.Cos(angle)),
						transform.position.y + (BLOOD_SPLAT_SPREAD_DISTANCE * Mathf.Sin(angle))
					);
				}
			}

			for (int i = 0; i < number; i++)
				Instantiate(_bloodSplatPrefabs[Random.Range(0, _bloodSplatPrefabs.Length)], positions[i], Quaternion.identity);
		}
	}
}
