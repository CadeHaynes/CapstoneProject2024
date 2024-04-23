using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth {
	public class PlayerHealth : MonoBehaviour
	{
		/*
		 * MAX_HEALTH is the starting health.
		 * _health is a simple health pool.
		 * _uiRagdoll is tracked in order to visually apply injuries.
		 */
		private const float MAX_HEALTH = 100.0f;
		private float _health = MAX_HEALTH;
		[SerializeField] private UI.UIRagdoll _uiRagdoll;

		/*
		 * Applies the given damage (type and severity).
		 * 
		 * Subtracts the damage severiy from _health.
		 * Sends damage to the UIRagdoll to display the injuries.
		 */
		public void Damage(Damage damage)
		{
			_health -= damage.Severity;

			if (_uiRagdoll == null)
				Debug.LogError("PlayerHealth tried to apply damage while _uiRagdoll is null!"); return;
			
			//_uiRagdoll.Damage()
		}
	}
}