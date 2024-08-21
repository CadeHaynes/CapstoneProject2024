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
		[SerializeField] private PlayerCamera _camera;
		[SerializeField] private readonly float ZOOM_SCALE = 3.0f;
		[SerializeField] private readonly float ZOOM_PERIOD = 2.0f;
		[SerializeField] private readonly float TIME_SLOW_SCALE = 0.5f;
		[SerializeField] private readonly float TIME_SLOW_PERIOD = 2.0f;
		private const float MAX_BLOOD_TRICKLE = 30.0f;
		
		private ParticleSystem _bloodTrickle;
		private float _timeStartedSlowmo = 0.0f;
		private bool _inSlomo = false;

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

		public void Update()
		{
			if (_inSlomo && Time.time > _timeStartedSlowmo + TIME_SLOW_PERIOD)
			{
				_inSlomo = false;
				Time.timeScale = 1.0f;
			}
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
			_camera.Zoom(ZOOM_PERIOD, ZOOM_SCALE);
		}

		public void SlowTime()
		{
			Time.timeScale = TIME_SLOW_SCALE;
			_inSlomo = true;
			_timeStartedSlowmo = Time.time;
		}
	}
}
