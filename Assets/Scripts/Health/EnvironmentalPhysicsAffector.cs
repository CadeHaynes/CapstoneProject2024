using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This class applies forces and attaches characters to joints for the effects of hazards

namespace Health
{
	public class EnvironmentalPhysicsAffector : MonoBehaviour
	{
		private FixedJoint2D _joint;
		private Rigidbody2D _rigidbody;

		public void Awake()
		{
			_joint = GetComponent<FixedJoint2D>();
			if (_joint == null)
			{
				Debug.LogError("Could not find FixedJoint2D in EnvironmentalPhysicsAffector!");
				return;
			}
			_joint.enabled = false;

			_rigidbody = GetComponent<Rigidbody2D>();
			if (_rigidbody == null)
			{
				Debug.LogError("Could not find Rigidbody2D in EnvironmentalPhysicsAffector!");
				return;
			}
		}

		public void Attach(Collider2D collider)
		{
			Vector2 pos = collider.ClosestPoint(_rigidbody.transform.position);
			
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
		}
	}
}