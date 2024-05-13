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
		[SerializeField] private string _damageType;
		[SerializeField] private float _velocityMultiplier;
		[SerializeField] private float _minimumDamage;
		[SerializeField] private float _velocityThreshold;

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
			{
				severity = velocity * _velocityMultiplier + _minimumDamage;
			}

			return new Damage(severity, _damageType);
		}
	}
}