using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerDamageSensor : MonoBehaviour
	{
		[SerializeField] private PlayerHealth _playerHealth;

		//private Dictionary<string, Damage> _damageBuffers;
		private Dictionary<string, float> _damageBufferTimers;
		private float _injuryBufferTimer = 0.1f;

		// Set to true in the inspector to display information about damage taken in the console.
		public bool PrintDamageInformation = false;

		// Checks that _playerHealth has been set and initialises dictionaries.
		public void Start()
		{
			if (_playerHealth == null)
				Debug.LogError("PlayerHealth has not been set in PlayerDamageSensor!");

			//_damageBuffers = new Dictionary<string, Damage>();
			_damageBufferTimers = new Dictionary<string, float>();
		}

		/*
		 * For all timers x of _damageBufferTimers, check if it has reached the end
		 * If so, calls _applyDamage() to apply the noncontinuous damage of _damageBuffers[x]
		 * Then removes the entries in _damageBuffers and _damageBufferTimers
		 */
		public void FixedUpdate()
		{
			List<string> timersToEnd = new List<string>();
			foreach (KeyValuePair<string, float> timer in _damageBufferTimers)
			{
				if (timer.Value < Time.time)
				{
					//_playerHealth.Damage(_damageBuffers[timer.Key]);
					timersToEnd.Add(timer.Key);
				}
			}

			foreach (string timer in timersToEnd)
			{
				//_damageBuffers.Remove(timer);
				_damageBufferTimers.Remove(timer);
			}
		}

		// Called anytime a hazard collides with a DamageSensorHelper
		public void HazardCollisionEnter(Hazard hazard, Collider2D collider, Vector2 velocity)
		{
			Damage damage = hazard.GetDamage(velocity.magnitude);

			if (PrintDamageInformation)
			{
				Debug.Log("Collision with hazard at velocity: " + velocity + ". "
					+ "Collision may do " + damage.Severity + " " + damage.Type + " damage.");
			}
			
			if (hazard.IsContinuous())
			{
				_playerHealth.Damage(damage);
				_playerHealth.ApplyHazardInitialEffects(hazard, collider);
			}
			else
			{
				_requestBufferedDamage(damage);

				if (!_damageBufferTimers.ContainsKey(damage.Type))
				{
					_playerHealth.ApplyHazardInitialEffects(hazard, collider);
				}
				else
				{
					if (hazard.IsDisposable())
						Destroy(hazard.gameObject);
				}
			}
		}

		// Called each FixedUpdate while a hazard is colliding with a DamageSensorHelper
		public void HazardCollisionStay(Hazard hazard)
		{
			if (hazard.IsContinuous())
			{
				_playerHealth.Damage(hazard.GetDamage(0.0f));
				_playerHealth.ApplyHazardContinuousEffects(hazard);
			}
		}

		// Called anytime a hazard exits a collision with a DamageSensorHelper
		public void HazardCollisionExit(Hazard hazard)
		{
			if (hazard.IsSticky())
				_playerHealth.Damage(hazard.GetDamage(0.0f));
		}

		// Apply the damage through the buffer; it is delayed and replaces or is replaced by any other buffered damage
		// of the same type
		private void _requestBufferedDamage(Damage damage)
		{
			if (!_damageBufferTimers.ContainsKey(damage.Type))
			{
				_damageBufferTimers.Add(damage.Type, Time.time + _injuryBufferTimer);
				_playerHealth.Damage(damage);
				//_damageBuffers.Add(damage.Type, damage);
			}
			/*else
			{
				if (_damageBuffers[damage.Type].Severity < damage.Severity)
					_damageBuffers[damage.Type] = damage;
			}*/
		}
	}
}