using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Environment {
	public class LaserTurret : Laser
	{
		private EdgeCollider2D _edgeCollider;

		public new void Awake()
		{
			_setParameters("LaserTurret", new Vector2(0.0f, 2.0f), LayerMask.GetMask("Player", "Hookable", "Interactable"));
			base.Awake();
			
			_edgeCollider = GetComponent<EdgeCollider2D>();
			if (_edgeCollider == null)
				Debug.LogError("EdgeCollider2D missing in " + _name + "!");
		}

		public void Update()
		{
			if (_on)
			{
				_updateLaserLine();
				_updateLaserCollider();
			}
		}

		private void _updateLaserCollider()
		{
			Vector2 startPoint = _getLaserStartPoint();
			Vector2 endPoint = _getLaserEndPoint();

			List<Vector2> colliderPoints = new List<Vector2>() {startPoint, endPoint};
			_edgeCollider.SetPoints(colliderPoints);
		}
	}
}