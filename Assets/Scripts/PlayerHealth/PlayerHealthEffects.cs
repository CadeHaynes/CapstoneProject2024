using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerHealthEffects : MonoBehaviour
	{
		[SerializeField] private GameObject _bloodStandardPrefab;
		[SerializeField] private GameObject _bloodContinuousPrefab;
		[SerializeField] private GameObject _bloodInjuryPrefab;
		[SerializeField] private GameObject _bloodTricklePrefab;
		[SerializeField] private GameObject _bloodHosePrefab;
		[SerializeField] private GameObject[] _bloodSplatPrefabs;
		[SerializeField] private PlayerCamera _camera;
		[SerializeField] private float ZOOM_SCALE = 3.0f;
		[SerializeField] private float ZOOM_PERIOD = 2.5f;
		[SerializeField] private float TIME_SLOW_SCALE = 0.1f;
		[SerializeField] private float TIME_SLOW_PERIOD = 2.5f;
		[SerializeField] private float BLOOD_SPLAT_SPREAD_DISTANCE;
		private const float MAX_BLOOD_TRICKLE = 30.0f;
		
		private ParticleSystem _bloodTrickle;
		private float _timeStartedSlowmo = 0.0f;
		private bool _inSlomo = false;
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

			// Adjusts zoom and time slow periods by the time slow scale
			ZOOM_PERIOD *= TIME_SLOW_SCALE;
			TIME_SLOW_PERIOD *= TIME_SLOW_SCALE;
		}

		public void Update()
		{
			if (_inSlomo && Time.time > _timeStartedSlowmo + TIME_SLOW_PERIOD)
			{
				_inSlomo = false;
				Time.timeScale = 1.0f;
			}
		}

		public void SprayStandardBlood(float severity)
		{
			GameObject blood = Instantiate(_bloodStandardPrefab, transform);
			BloodParticles bloodParticles = blood.GetComponent<BloodParticles>();
			if (bloodParticles != null)
			{
				bloodParticles.Severity = severity / 25.0f;
			}
		}

		public void SprayContinuousBlood()
		{
			Instantiate(_bloodContinuousPrefab, transform);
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

		public void CancelEffects()
		{
			Time.timeScale = 1.0f;
		}
	}
}
