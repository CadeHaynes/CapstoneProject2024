using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerDamageSensor : MonoBehaviour
	{
		/*
		 * _maxVelocities is the number of velocities stored at a time.
		 * _playerHealth
		 * _movementHandler controls the player movement. It's used here to enable/disable
		 * gravity and to get the velocity.
		 * _velocities contains the velocities of the last few (up to _maxVelocities) physics
		 * steps. The highest value is chosen when there is a collision. The velocity values
		 * are stored as squared values.
		 */
		private const int _maxVelocities = 10;
		[SerializeField] private PlayerHealth _playerHealth;
		[SerializeField] private PlayerHazardController _playerHazardController;
		[SerializeField] private Rigidbody2D _rigidbody;
		private Queue<float> _velocities;

		/*
		 * Set to true in the inspector to display information about damage taken in the console.
		 */
		public bool PrintDamageInformation = false;

		/*
		 * Gets the highest velocity stored and returns it.
		 * Also empties the queue until there is only one value left.
		 * The value returned is the square rooted (i.e. correct) velocity.
		 * 
		 * First it checks that there is at least one velocity stored.
		 * Then, in a loop, _velocities is dequeued until there is one left.
		 * In the loop, if the value dequeued is more than max, max is set to that value.
		 * Finally, max is square rooted and returned.
		 */
		private float _getMaxVelocity()
		{
			if (_velocities.Count < 1)
			{
				Debug.LogError("Trying to get max velocity for PlayerDamageSensor but there are none logged!");
				return -1.0f;
			}

			float max = 0.0f;
			while (_velocities.Count > 1)
			{
				float next = _velocities.Dequeue();
				if (next > max)
					max = next;
			}

			return Mathf.Sqrt(max);
		}
		
		/*
		 * Called on the first frame when the script is enabled.
		 * 
		 * Checks that _playerHealth, _playerHazardController and _rigidbody has been set.
		 * The _velocities queue is initialised.
		 */
		public void Start()
		{
			if (_playerHealth == null)
				Debug.LogError("PlayerHealth has not been set in PlayerDamageSensor!");
			if (_playerHazardController == null)
				Debug.LogError("PlayerHazardController has not been set in PlayerDamageSensor!");
			if (_rigidbody == null)
				Debug.LogError("Rigidbody2D has not been set in PlayerDamageSensor!");

			_velocities = new Queue<float>();
		}

		/*
		 * Called every physics step.
		 * 
		 * Adds the current (squared) velocity to the end of the _velocities queue.
		 * If over the limit (_maxVelocities), remove the last value of the queue.
		 */
		public void FixedUpdate()
		{
			_velocities.Enqueue(_rigidbody.velocity.sqrMagnitude);

			if (_velocities.Count > _maxVelocities)
				_velocities.Dequeue();
		}

		private Hazard _getHazard(Collider2D collider)
		{
			Hazard hazard = collider.transform.GetComponent<Hazard>();
			
			if (hazard == null)
			{
				Debug.LogError("Collided with object " + collider.gameObject.name + " in hazard layer, but the collider does not contain the Hazard script!");
				return null;
			}

			return hazard;
		}

		private void _damage(Hazard hazard)
		{
			float velocity = _getMaxVelocity();
			Damage damage = hazard.GetDamage(velocity);

			if (damage.Severity > 0.0f)
			{
				_playerHealth.Damage(damage, hazard.IsContinuous());

				if (PrintDamageInformation)
				{
					Debug.Log("Collision with hazard at velocity: " + velocity);
					Debug.Log("Collision did " + damage.Severity + " " + damage.Type + " damage.");
				}
			}
		}

		/*
		 * When detecting a hazard, applies affects (if applicable):
		 *   Attaches player to hazard
		 *   Applies damage
		 *   Pushes the player
		 *   Destroys the hazard
		 */
		public void OnTriggerEnter2D(Collider2D collider)
		{
			Hazard hazard = _getHazard(collider);
			if (hazard == null)
				return;

			if (hazard.IsSharp())
				_playerHazardController.Attach(collider.ClosestPoint(_rigidbody.transform.position));

			_damage(hazard);

			if (hazard.Force != Vector2.zero)
			{
				//_playerHazardController.Push(hazard.Force);
			}

			if (hazard.IsDisposable())
				Destroy(hazard.gameObject);
		}

		/*
		 * When exiting a hazard, applies damage if sharp
		 */
		public void OnTriggerExit2D(Collider2D collider)
		{
			Hazard hazard = _getHazard(collider);
			if (hazard == null)
				return;

			if (hazard.IsSharp())
				_damage(hazard);
		}

		/*
		 * When inside a hazard, if the hazard is continuous:
		 *   Applies damage
		 *   Pushes the player
		 */
		public void OnTriggerStay2D(Collider2D collider)
		{
			Hazard hazard = _getHazard(collider);
			if (hazard == null)
				return;

			if (hazard.IsContinuous())
			{
				_damage(hazard);
				if (hazard.Force != Vector2.zero)
					_playerHazardController.Push(hazard.Force);
			}
		}
	}
}