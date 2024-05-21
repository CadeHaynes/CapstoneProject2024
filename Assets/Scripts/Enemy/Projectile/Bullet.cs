using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
	public class Bullet : MonoBehaviour
	{
		[SerializeField] private GameObject _bulletBreakParticles;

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
			Destroy(gameObject);
		}

		private void _createBreakParticles()
		{
			Instantiate(_bulletBreakParticles, transform.position, Quaternion.identity);
		}
	}
}