using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PlayerHealth
{
	public class PlayerHealth : MonoBehaviour
	{
		[SerializeField] private float MAX_HEALTH;
		[SerializeField] private float HEALTH_INJURY_STEP;
		[SerializeField] private float BLOOD_SPLAT_THRESHOLD_MIN;
		[SerializeField] private float BLOOD_SPLAT_THRESHOLD_MAX;
		[SerializeField] private float SLOWMO_THRESHOLD;
		[SerializeField] private float BLOOD_HOSE_THRESHOLD;
		[SerializeField] private float RECENT_DAMAGE_BUFFER_TIME;
		[SerializeField] private int INJURY_SCORE;
		
		[SerializeField] private PlayerHealthEffects _healthEffects;
		[SerializeField] private PlayerHazardController _playerHazardController;
		[SerializeField] private Rigidbody2D _rigidbody;
		
		[SerializeField] private HealthBar _healthBar;
		[SerializeField] private BodyInjuries.BodyInjuries _bodyInjuries;
		[SerializeField] private PlayerScore _playerScore;
		[SerializeField] private UI.UIRagdoll _uiRagdoll;

		private float _health;
		private float _lastInjuryHealthValue;
		private float _recentDamage = 0.0f;
		private float _recentDamageResetTime = 0.0f;

		public void Start()
		{
			_health = MAX_HEALTH;
			_lastInjuryHealthValue = MAX_HEALTH;
			
			if (_healthEffects == null)
				Debug.LogError("PlayerHealthEffects missing in PlayerHealth!");

			if (_healthBar != null)
				_healthBar.UpdateHealthDisplay(_health);

			if (_playerScore != null)
				gameObject.GetComponent<PlayerScore>();

			if (_playerHazardController == null)
				Debug.LogError("PlayerHazardController has not been set in PlayerHealth!");

			if (_rigidbody == null)
				Debug.LogError("Rigidbody2D has not been set in PlayerHealth!");
		}

		public void FixedUpdate()
		{
			if (Time.time > _recentDamageResetTime)
				_recentDamage = 0.0f;
		}

		private void _die()
		{
			_healthEffects.CancelEffects();
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		/*
		 * Applies the given damage (type and severity).
		 * 
		 * Subtracts the damage severiy from _health.
		 * Sends damage to the UIRagdoll to display the injuries (if available).
		 */
		public void Damage(Damage damage)
		{
			if (damage.Severity <= 0.0f)
				return;

			_health -= damage.Severity;
			if (_health < 0) _health = 0.0f;

			_recentDamage += damage.Severity;
			_recentDamageResetTime = Time.time + RECENT_DAMAGE_BUFFER_TIME;

			if (_uiRagdoll != null)
				_uiRagdoll.Damage(damage);

			if (_healthBar != null)
				_healthBar.UpdateHealthDisplay(_health);

			// Blood splats (threshold interpolates between min and max, based on player health out of max health)
			float bloodSplatThreshold = BLOOD_SPLAT_THRESHOLD_MIN + ((BLOOD_SPLAT_THRESHOLD_MAX - BLOOD_SPLAT_THRESHOLD_MIN) * (_health / MAX_HEALTH));
			if (_recentDamage > (bloodSplatThreshold))
			{
				int splatNumber = (int)(_recentDamage / bloodSplatThreshold);
				_healthEffects.BloodSplat(splatNumber);
			}

			// Blood particles
			_healthEffects.SprayStandardBlood(damage.Severity);

			// Blood hose particles
			if (_recentDamage > BLOOD_HOSE_THRESHOLD)
				_healthEffects.StartHoseBloodTrickle();

			// Slowmo and zoom
			if (_recentDamage > SLOWMO_THRESHOLD)
			{
				_healthEffects.Zoom();
				_healthEffects.SlowTime();
				_recentDamage = 0.0f;
			}

			// Apply injuries
			if (_bodyInjuries != null)
			{
				if (_health <= _lastInjuryHealthValue - HEALTH_INJURY_STEP)
				{
					int injuryEffect = _bodyInjuries.Injure();
					
					switch (injuryEffect)
					{
						case 1:
							// Was injured normally
							break;
						case 2:
							// Was injured, and lost a limb
							_healthEffects.SprayInjuryBlood();
							_healthEffects.BloodSplat(4);
							_healthEffects.Zoom();
							_healthEffects.SlowTime();
							break;
						default:
							// No injury possible
							break;
					}
					_lastInjuryHealthValue = _health;

					if (_playerScore != null)
						_playerScore.AddScore(INJURY_SCORE);
				}
			}

			if (_playerScore)
				_playerScore.AddScore(Mathf.FloorToInt(damage.Severity));
			
			if (_health / MAX_HEALTH < 0.7f)
				_healthEffects.SetBloodTrickle((MAX_HEALTH - _health) / MAX_HEALTH);

			// Death
			if (_health <= 0.0f)
			{
				_die();
			}
		}

		// Apply effects of the hazard for when the hazard first comes in contact
		public void ApplyHazardInitialEffects(Hazard hazard, Collider2D collider)
		{
			if (hazard.IsSticky())
				_playerHazardController.Attach(collider.ClosestPoint(_rigidbody.transform.position));

			if (hazard.Force != Vector2.zero)
			{
				_playerHazardController.Push(hazard.Force);
			}

			if (hazard.IsDisposable())
				Destroy(hazard.gameObject);
		}

		// Apply effects of the continuous hazard for during contact
		public void ApplyHazardContinuousEffects(Hazard hazard)
		{
			if (hazard.Force != Vector2.zero)
				_playerHazardController.Push(hazard.Force);
		}
	}
}