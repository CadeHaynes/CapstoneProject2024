using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerHazardController : MonoBehaviour
	{
		private FixedJoint2D _joint;
		//private SliderJoint2D _joint;
		private Rigidbody2D _rigidbody;
		private Rigidbody2D[] _rigidbodies;
		private Vector2 _currentForce = Vector2.zero;
		private Vector2 _previousForce = Vector2.zero;

		public void Awake()
		{
			_joint = GetComponent<FixedJoint2D>();
			if (_joint == null)
			{
				Debug.LogError("Could not find FixedJoint2D in PlayerHazardController!");
				return;
			}
			/*_joint = GetComponent<SliderJoint2D>();
			if (_joint == null)
			{
				Debug.LogError("Could not find SliderJoint2D in PlayerHazardController!");
				return;
			}*/
			_joint.enabled = false;

			_rigidbody = GetComponent<Rigidbody2D>();
			if (_rigidbody == null)
			{
				Debug.LogError("Could not find Rigidbody2D in PlayerHazardController!");
				return;
			}

			_rigidbodies = GetComponentsInChildren<Rigidbody2D>();
			if (_rigidbodies.Length <= 0)
			{
				Debug.LogError("No Rigidbody2D's found in PlayerHazardController!");
				return;
			}
		}

		public void FixedUpdate()
		{
			_previousForce = _currentForce;
			_currentForce = Vector2.zero;
		}

		public void Attach(Vector2 pos)
		{
			_joint.enabled = true;
			_joint.connectedAnchor = pos;
		}

		public void Detach()
		{
			_joint.enabled = false;
		}

		public void Push(Vector2 force)
		{
			_rigidbody.AddForce(force);
			_currentForce += force;
		}

		public Vector2 GetForce()
		{
			return _previousForce;
		}
	}
}