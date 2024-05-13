using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerHazardAttacher : MonoBehaviour
	{
		private Rigidbody2D[] _rigidbodies;
		private float _defaultGravity;

		public void Awake()
		{
			_rigidbodies = GetComponentsInChildren<Rigidbody2D>();
			if (_rigidbodies.Length <= 0)
			{
				Debug.LogError("No Rigidbody2D's found in PlayerHazardAttacher!");
				return;
			}
			
			_defaultGravity = _rigidbodies[0].gravityScale;
		}

		public void Attach()
		{
			_setGravity(0.0f);
		}

		public void Detach()
		{
			_setGravity(_defaultGravity);
		}

		private void _setGravity(float newGravity)
		{
			foreach (Rigidbody2D body in _rigidbodies)
			{
				body.gravityScale = newGravity;
			}
		}
	}
}