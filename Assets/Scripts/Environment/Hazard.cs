using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public struct Damage
	{
		public float Severity;
		public string Type;

		public Damage(float severity, string type)
		{
			Severity = severity;
			Type = type;
		}
	}

	public class Hazard : MonoBehaviour
	{
		[SerializeField] private bool _isContinuous = false;
		[SerializeField] private bool _isSticky = false;
		[SerializeField] private bool _isDisposable = false;
		[SerializeField] private string _damageType = "projectile";
		[SerializeField] private float _velocityMultiplier;
		[SerializeField] private float _minimumDamage;
		[SerializeField] private float _velocityThreshold;
		[SerializeField] private GameObject _deathParticlePrefab;
		[SerializeField] private GameObject _parent;
		public Vector2 Force = Vector2.zero;

		private readonly float DAMAGE_MIN_WAIT_TIME = 0.01f;
		private float _lastDamage = 0.0f;

		/*
		 * Returns the damage of colliding with this hazard at the given velocity.
		 *
		 * Returns 0 damage if under the VelocityThreshold.
		 * Returns s=vm+c damage if over the VelocityThreshold.
		 * Returns a Damage struct with severity and type.
		 */
		public Damage GetDamage(float velocity)
		{
			float severity = 0.0f;

			if (velocity > _velocityThreshold)
				severity = velocity * _velocityMultiplier + _minimumDamage;

			if (_isContinuous)
			{
				float soonestDamageTime = _lastDamage + DAMAGE_MIN_WAIT_TIME;
				
				if (soonestDamageTime > Time.time)
					severity = 0.0f;
			}

			if (severity > 0.0f)
				_lastDamage = Time.time;

			return new Damage(severity, _damageType);
		}

		public bool IsSticky()
		{
			return _isSticky;
		}

		public bool IsContinuous()
		{
			return _isContinuous;
		}

		public bool IsDisposable()
		{
			return _isDisposable;
		}

		public void SpawnDeathParticles()
		{
			if (_deathParticlePrefab != null)
			{
				Instantiate(_deathParticlePrefab, transform.position, Quaternion.identity);
			}
		}

		public void OnDestroy()
		{
			if (_parent != null)
			{
				Destroy(_parent);
			}
		}
	}
}