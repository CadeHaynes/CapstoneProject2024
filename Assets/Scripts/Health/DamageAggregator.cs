using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This class takes input from DamageSensors and aggregates them into _damage* function calls for the subclass to define
// Damage events are aggregated in a way that discards events happening at the same time.

namespace Health
{
	public abstract class DamageAggregator : MonoBehaviour
	{
		[SerializeField] private float GENERIC_DAMAGE_MINIMUM_MOMENTUM;
		[SerializeField] private float GENERIC_DAMAGE_MULTIPLIER;
		
		private float _bluntForceTimer = -1.0f;
		private float _injuryBufferTimer = 0.1f;
		private float _sharpTimer = -1.0f;
		private float _sharpBufferTimer = 1.0f;
		private List<Hazard> _hazardsDetectedThisFrame;

		// Checks that _playerHealth has been set and initialises dictionaries.
		public virtual void Start()
		{
			_hazardsDetectedThisFrame = new List<Hazard>();
		}

		public virtual void FixedUpdate()
		{
			if (_bluntForceTimer < Time.time)
				_bluntForceTimer = -1.0f;

			if (_sharpTimer < Time.time)
				_sharpTimer = -1.0f;

			_hazardsDetectedThisFrame.Clear();
		}

		protected abstract void _damageEnter(Damage damage, Hazard hazard, Collider2D collider);
		protected abstract void _damageStay(Damage damage, Hazard hazard);
		protected abstract void _damageExit(Damage damage);

		public Rigidbody2D Rigidbody
		{
			get {return gameObject.GetComponent<Rigidbody2D>();}
		}

		private Damage _getGenericDamage(Collider2D collider, Vector2 relVelocity)
		{
			float mass = Rigidbody.mass;
				
			if (collider.attachedRigidbody != null && collider.attachedRigidbody.isKinematic)
				mass = collider.attachedRigidbody.mass / 10.0f;
			
			float momentum = relVelocity.magnitude * mass;
			if (momentum < GENERIC_DAMAGE_MINIMUM_MOMENTUM)
				momentum = 0.0f;
			
			float severity = momentum * GENERIC_DAMAGE_MULTIPLIER;

			return new Damage(severity, "blunt");
		}

		// Called anytime a hazard collides with a DamageSensorHelper
		public void HazardCollisionEnter(Hazard hazard, Collider2D collider, Vector2 relVelocity)
		{
			Damage damage;
			
			if (hazard == null)
				damage = _getGenericDamage(collider, relVelocity);
			else
				damage = hazard.GetDamage(relVelocity.magnitude);

			if (damage.Severity <= 0.0f)
				return;
			
			switch (damage.Type)
			{
				case "blunt":
					if (_bluntForceTimer < 0.0f)
					{
						_bluntForceTimer = Time.time + _injuryBufferTimer;
						_damageEnter(damage, hazard, collider);
						BodyCollidingAudio audio = gameObject.GetComponentInChildren<BodyCollidingAudio>();
						if (audio != null) audio.GetCollision(damage.Severity);
					}
					else
					{
						if (hazard != null && hazard.IsDisposable())
							Destroy(hazard.gameObject);
					}
					
					break;
				case "projectile":
					if (hazard == null)
						return;

					if (_hazardsDetectedThisFrame.Contains(hazard))
						return;
					
					_hazardsDetectedThisFrame.Add(hazard);
					_damageEnter(damage, hazard, collider);

					if (hazard.IsDisposable())
						Destroy(hazard.gameObject);

					break;
				case "sharp":
					if (hazard == null)
							return;

					if (_sharpTimer < 0.0f)
					{
						_sharpTimer = Time.time + _sharpBufferTimer;
						_damageEnter(damage, hazard, collider);
					}
					else
					{
						if (hazard.IsDisposable())
							Destroy(hazard.gameObject);
					}
					break;
			}
		}

		// Called each FixedUpdate while a hazard is colliding with a DamageSensorHelper
		public void HazardCollisionStay(Hazard hazard)
		{
			if (hazard == null) return;
			
			if (hazard.IsContinuous())
			{
				_damageStay(hazard.GetDamage(0.0f), hazard);
			}
		}

		// Called anytime a hazard exits a collision with a DamageSensorHelper
		public void HazardCollisionExit(Hazard hazard)
		{
			if (hazard == null) return;
			
			if (hazard.IsSticky())
				_damageExit(hazard.GetDamage(0.0f));
		}
	}
}