using System.Collections;
using System.Collections.Generic;
using Enemy;
using UnityEngine;

namespace Enemy
{
	public class Bullet : MonoBehaviour
	{
		[SerializeField] private float _knockbackForce;
		[SerializeField] private PlayerHealth.Hazard _hazard;

		private Rigidbody2D _rigidbody;

		public void Start()
		{
			if (_hazard == null)
			{
				Debug.LogError("Missing Hazard in bullet!");
				return;
			}

			_rigidbody = gameObject.GetComponent<Rigidbody2D>();
			if (_rigidbody == null)
			{
				Debug.LogError("Could not find Rigidbody2D component in Bullet!");
				return;
			}

			_hazard.Force = _rigidbody.velocity.normalized * _knockbackForce;

			Vector2 v = _rigidbody.velocity;
			var angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
			transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
		}
		
		public void OnTriggerEnter2D(Collider2D col)
		{
			_hazard.SpawnDeathParticles();
			Destroy(gameObject);
		}
			/*_createBreakParticles();

			//logic below is for applying force to player when hit
			if (col.gameObject.layer == LayerMask.NameToLayer("BodyParts") || col.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				var ragdoll = GameObject.Find("Player");
				var rdCol = ragdoll.GetComponent<Rigidbody2D>();

				Vector3 forceDirection = _rigidbody.velocity.normalized;
				float forceMagnitude = _rigidbody.velocity.magnitude * _knockbackForce;

				rdCol.AddForce(forceDirection * forceMagnitude, ForceMode2D.Impulse);
			}

			Destroy(gameObject);
		}

		private void _createBreakParticles()
		{
			Instantiate(_bulletBreakParticles, transform.position, Quaternion.identity);
		}*/
	}
}