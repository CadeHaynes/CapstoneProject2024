using System.Collections;
using System.Collections.Generic;
using Cade.Enemy;
using UnityEngine;

namespace Enemy
{
	public class Bullet : MonoBehaviour
	{
		[SerializeField] private GameObject _bulletBreakParticles;
		[SerializeField] private float _knockbackForce;

		private Rigidbody2D _rigidbody;

		public void Start()
		{
			_rigidbody = gameObject.GetComponent<Rigidbody2D>();
			if (_rigidbody == null)
				Debug.LogError("Missing Rigidbody2D in Bullet!");
			
			Vector2 v = _rigidbody.velocity;
			var angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
			transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
		}
		
		public void OnCollisionEnter2D(Collision2D col)
		{
			_createBreakParticles();

			//logic below is for applying force to player when hit
			if (col.gameObject.layer == LayerMask.NameToLayer("BodyParts") || col.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				var ragdoll = GameObject.Find("Player/Ragdoll");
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
		}
	}
}