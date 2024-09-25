using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;



namespace Health
{
	public abstract class CharacterHealth : DamageAggregator
	{
		[SerializeField] private float MAX_HEALTH;
		[SerializeField] private float HEALTH_INJURY_STEP;
		[SerializeField] private float BLOOD_SPLAT_THRESHOLD_MIN;
		[SerializeField] private float BLOOD_SPLAT_THRESHOLD_MAX;
		[SerializeField] private float BLOOD_HOSE_THRESHOLD;
		[SerializeField] private float RECENT_DAMAGE_BUFFER_TIME;
		[SerializeField] private float BLOOD_SPRAY_MULTIPLIER;
		[SerializeField] private float MAX_BLOOD_SPRAY;
		[SerializeField] private float LIMB_LOSS_BLOOD_AMOUNT;
		[SerializeField] private float GENERIC_DAMAGE_MULTIPLIER;
		[SerializeField] private float GENERIC_DAMAGE_MINIMUM_VELOCITY;
		[SerializeField] private float MAX_BLOOD_TRICKLE;
		
		[SerializeField] private BodyInjuries.BodyInjuries _bodyInjuries;

		private BloodSpawner _bloodSpawner;
		private EnvironmentalPhysicsAffector _environmentalPhysicsAffector;

		protected float _health;
		private float _lastInjuryHealthValue;
		protected float _recentDamage = 0.0f;
		private float _recentDamageResetTime = 0.0f;

		public override void Start()
		{
			base.Start();
			
			_health = MAX_HEALTH;
			_lastInjuryHealthValue = MAX_HEALTH;

			_bloodSpawner = GetComponent<BloodSpawner>();
			if (_bloodSpawner == null)
				Debug.LogError("CharacterHealth could not find BloodSpawner!");
			
			_environmentalPhysicsAffector = GetComponent<EnvironmentalPhysicsAffector>();
			if (_environmentalPhysicsAffector == null)
				Debug.LogError("CharacterHealth could not find EnvironmentalPhysicsAffector!");
		}

		public override void FixedUpdate()
		{
			base.FixedUpdate();
			
			if (Time.time > _recentDamageResetTime)
				_recentDamage = 0.0f;
		}

		protected override void _damageEnter(Damage damage, Hazard hazard, Collider2D collider)
		{
			_damage(damage);
			_applyHazardInitialEffects(hazard, collider);
		}

		protected override void _damageStay(Damage damage, Hazard hazard)
		{
			_damage(damage);
			_applyHazardContinuousEffects(hazard);
		}

		protected override void _damageExit(Damage damage)
		{
			_damage(damage);
		}

		protected override void _damageNoHazard(Collider2D collider, Vector2 velocity)
		{
			if (velocity.magnitude < GENERIC_DAMAGE_MINIMUM_VELOCITY)
				return;
			
			float severity = velocity.magnitude * GENERIC_DAMAGE_MULTIPLIER;
			_damage(new Damage(severity, "blunt"));
		}

		protected abstract void _die();
		protected virtual void _damageExtraEffects(Damage damage) {return;}
		protected virtual void _limbLossEffects() {return;}
		protected virtual void _injuryEffects() {return;}

		private void _damage(Damage damage)
		{
			if (damage.Severity <= 0.0f)
				return;

			_health -= damage.Severity;
			if (_health < 0) _health = 0.0f;

			// Updates _recentDamage to be used for blood effects
			_recentDamage += damage.Severity;
			_recentDamageResetTime = Time.time + RECENT_DAMAGE_BUFFER_TIME;
			
			_applyBloodEffects(damage);
			_applyInjuries();

			// Extra effects for the character subclass to specify
			_damageExtraEffects(damage);

			// Checks for character death
			if (_health <= 0.0f) _die();
		}

		protected void _applyBloodEffects(Damage damage)
		{
			// Blood splats (threshold interpolates between min and max, based on player health out of max health)
			float bloodSplatThreshold = BLOOD_SPLAT_THRESHOLD_MIN + ((BLOOD_SPLAT_THRESHOLD_MAX - BLOOD_SPLAT_THRESHOLD_MIN) * (_health / MAX_HEALTH));
			if (_recentDamage > (bloodSplatThreshold))
			{
				int splatNumber = (int)(_recentDamage / bloodSplatThreshold);
				_bloodSpawner.BloodSplat(splatNumber);
			}

			// Spawn blood particles
			float bloodSprayAmount = damage.Severity * BLOOD_SPRAY_MULTIPLIER;
			if (bloodSprayAmount > 0.0f)
			{
				if (bloodSprayAmount > MAX_BLOOD_SPRAY) bloodSprayAmount = MAX_BLOOD_SPRAY;
				_bloodSpawner.SprayBlood(bloodSprayAmount);
			}

			// Blood hose particles
			if (_recentDamage > BLOOD_HOSE_THRESHOLD)
				_bloodSpawner.StartHoseBloodTrickle();

			_bloodSpawner.SetBloodTrickle(((MAX_HEALTH - _health) / MAX_HEALTH) * MAX_BLOOD_TRICKLE);
		}

		private void _applyInjuries()
		{
			// Apply injuries
			if (_bodyInjuries != null)
			{
				if (_health <= _lastInjuryHealthValue - HEALTH_INJURY_STEP)
				{
					int injuryEffect = _bodyInjuries.Injure();
					
					switch (injuryEffect)
					{
						// Was injured normally
						case 1:
							_injuryEffects();
							break;
						
						// Was injured, and lost a limb
						case 2:
							_bloodSpawner.SprayBlood(LIMB_LOSS_BLOOD_AMOUNT);
							_bloodSpawner.BloodSplat(4);
							_limbLossEffects();
							break;

						// No injury possible
						default:
							break;
					}
					_lastInjuryHealthValue = _health;
				}
			}
		}

		// Apply effects of the hazard for when the hazard first comes in contact
		private void _applyHazardInitialEffects(Hazard hazard, Collider2D collider)
		{
			if (hazard.IsSticky())
				_environmentalPhysicsAffector.Attach(collider);

			if (hazard.Force != Vector2.zero)
			{
				_environmentalPhysicsAffector.Push(hazard.Force);
			}

			if (hazard.IsDisposable())
				Destroy(hazard.gameObject);
		}

		// Apply effects of the continuous hazard for during contact
		private void _applyHazardContinuousEffects(Hazard hazard)
		{
			if (hazard.Force != Vector2.zero)
				_environmentalPhysicsAffector.Push(hazard.Force);
		}
	}
}