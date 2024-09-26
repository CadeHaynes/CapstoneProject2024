using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Health
{
	public class PlayerHealth : CharacterHealth
	{
		[SerializeField] private float SLOWMO_THRESHOLD;
		[SerializeField] private int INJURY_SCORE;
		
		[SerializeField] private PlayerCamera _camera;
		[SerializeField] private UI.HealthBar _healthBar;
		[SerializeField] private UI.PlayerScore _playerScore;
		[SerializeField] private UI.UIRagdoll _uiRagdoll;

		public override void Start()
		{
			base.Start();

			if (_camera == null)
				Debug.LogError("PlayerCamera was not set in PlayerHealth!");

			if (_healthBar != null)
				_healthBar.UpdateHealthDisplay(_health);

			if (_playerScore != null)
				_playerScore = gameObject.GetComponent<UI.PlayerScore>();
		}

		protected override void _die()
		{
			_camera.CancelSlomo();
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		protected override void _limbLossEffects()
		{
			_camera.Zoom();
			_camera.SlowTime();
			
			// Adds to the players score for getting an injury
			if (_playerScore != null) _playerScore.AddScore(INJURY_SCORE);
		}

		protected override void _injuryEffects()
		{
			// Adds to the players score for getting an injury
			if (_playerScore != null) _playerScore.AddScore(INJURY_SCORE);
		}

		protected override void _damageExtraEffects(Damage damage)
		{
			// Slowmo and zoom
			if (_recentDamage > SLOWMO_THRESHOLD)
			{
				_camera.Zoom();
				_camera.SlowTime();
				_recentDamage = 0.0f;
			}

			// Adds to the players score for damage taken
			if (_playerScore)
				_playerScore.AddScore(Mathf.FloorToInt(damage.Severity));

			// Updates the UIRagdoll and HealthDisplay
			if (_uiRagdoll != null)
				_uiRagdoll.Damage(damage);
			if (_healthBar != null)
				_healthBar.UpdateHealthDisplay(_health);
		}
	}
}