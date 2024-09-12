using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerDamageSensor : MonoBehaviour
	{
		[SerializeField] private PlayerHealth _playerHealth;

		private float _bluntForceTimer = -1.0f;
		private float _injuryBufferTimer = 0.1f;
		private List<Hazard> _hazardsDetectedThisFrame;

		// Set to true in the inspector to display information about damage taken in the console.
		public bool PrintDamageInformation = false;

		// Checks that _playerHealth has been set and initialises dictionaries.
		public void Start()
		{
			if (_playerHealth == null)
				Debug.LogError("PlayerHealth has not been set in PlayerDamageSensor!");

			_hazardsDetectedThisFrame = new List<Hazard>();
		}

		/*
		 * For all timers x of _damageBufferTimers, check if it has reached the end
		 * If so, calls _applyDamage() to apply the noncontinuous damage of _damageBuffers[x]
		 * Then removes the entries in _damageBuffers and _damageBufferTimers
		 */
		public void FixedUpdate()
		{
			if (_bluntForceTimer < Time.time)
				_bluntForceTimer = -1.0f;

			_hazardsDetectedThisFrame.Clear();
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
			
			if (hazard.IsContinuous() || damage.Type != "blunt")
			{
				if (_hazardsDetectedThisFrame.Contains(hazard))
					return;
				
				_playerHealth.Damage(damage);
				_playerHealth.ApplyHazardInitialEffects(hazard, collider);
				_hazardsDetectedThisFrame.Add(hazard);
				if (hazard.IsDisposable())
					Destroy(hazard.gameObject);
			}
			else
			{
				if (_bluntForceTimer < 0.0f)
				{
					_bluntForceTimer = Time.time + _injuryBufferTimer;
					_playerHealth.Damage(damage);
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
	}
}