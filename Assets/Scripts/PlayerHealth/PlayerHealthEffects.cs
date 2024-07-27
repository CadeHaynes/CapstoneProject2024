using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerHealthEffects : MonoBehaviour
	{
		[SerializeField] private GameObject _bloodParticlesPrefab;
		[SerializeField] private GameObject _bloodInjuryPrefab;
		[SerializeField] private GameObject _bloodTricklePrefab;
		private ParticleSystem _bloodTrickle;
		private const float MAX_BLOOD_TRICKLE = 30.0f;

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

		public void SprayBlood()
		{
			Instantiate(_bloodParticlesPrefab, transform);
		}

		public void SprayInjuryBlood()
		{
			Instantiate(_bloodInjuryPrefab, transform);
		}

		public void SetBloodTrickle(float ratio)
		{
			var em = _bloodTrickle.emission;
			em.rateOverTime = ratio * MAX_BLOOD_TRICKLE;
		}

		public void Zoom()
		{

		}
	}
}
