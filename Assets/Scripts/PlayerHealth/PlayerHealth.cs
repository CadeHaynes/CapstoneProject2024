using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PlayerHealth
{
	public class PlayerHealth : MonoBehaviour
	{
		/*
		 * MAX_HEALTH is the starting health.
		 * _health is a simple health pool.
		 * _uiRagdoll is tracked in order to visually apply injuries. _uiRagdoll is not required.
		 * _healthBar is the temporary health bar displayed in the UI.
		 */
		private const float MAX_HEALTH = 2000.0f;
		private const float HEALTH_INJURY_STEP = 25.0f;
		private float _health = MAX_HEALTH;
		private float _lastInjuryHealthValue = MAX_HEALTH;
		[SerializeField] private int INJURY_SCORE;
		
		[SerializeField] private PlayerHealthEffects _healthEffects;
		[SerializeField] private PlayerHazardController _playerHazardController;
		[SerializeField] private Rigidbody2D _rigidbody;
		
		[SerializeField] private HealthBar _healthBar;
		[SerializeField] private BodyInjuries.BodyInjuries _bodyInjuries;
		[SerializeField] private PlayerScore _playerScore;
		[SerializeField] private UI.UIRagdoll _uiRagdoll;

		public void Start()
		{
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

			Debug.Log("Damge: " + damage.Type);

			_health -= damage.Severity;
			
			if (_health <= 0.0f)
				SceneManager.LoadScene(SceneManager.GetActiveScene().name);

			if (_uiRagdoll != null)
				_uiRagdoll.Damage(damage);

			if (_healthBar != null)
				_healthBar.UpdateHealthDisplay(_health);

			if (_bodyInjuries != null)
			{
				if (_health <= _lastInjuryHealthValue - HEALTH_INJURY_STEP)
				{
					int injuryEffect = _bodyInjuries.Injure();
					
					switch (injuryEffect)
					{
						case 1:
							// Was injured normally
							//_healthEffects.SprayInjuryBlood();
							//_healthEffects.BloodSplat();
							break;
						case 2:
							// Was injured, and lost a limb
							_healthEffects.SprayInjuryBlood();
							_healthEffects.BloodSplat();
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

			_healthEffects.SprayStandardBlood(damage.Severity);
			
			if (_health / MAX_HEALTH < 0.7f)
				_healthEffects.SetBloodTrickle((MAX_HEALTH - _health) / MAX_HEALTH);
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