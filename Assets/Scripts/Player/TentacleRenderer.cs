using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tentacle {
	public class Tentacle : MonoBehaviour
	{
		/*
		 * _maxReach is the maximum distance that the tentacle can reach.
		 * _stickyLayer is the layer that this tentacle can attach to.
		 */
		public float _maxReach;
		public LayerMask _stickyLayer;

		/*
		 * _lineRenderer is used for drawing the tentacle.
		 */
		private LineRenderer _lineRenderer;

		/*
		 * _filter determines which objects can be hit with the tentacle.
		 */
		private ContactFilter2D _filter;

		public void Awake()
		{
			_lineRenderer = GetComponent<LineRenderer>();
			if (_lineRenderer == null)
				Debug.LogError("Line renderer component not found in Tentacle!");

			_filter = new ContactFilter2D();
			_filter.SetLayerMask(_stickyLayer);
		}

		private bool _findConnectionPoint(Vector2 direction, RaycastHit2D[] raycastHit)
		{
			RaycastHit2D[] hits = new RaycastHit2D[1];

			if (Physics2D.Raycast(transform.position, direction, _filter, hits, _maxReach) > 0)
			{
				raycastHit[0] = hits[0];
				return true;
			}
			else
				return false;
		}
		
		/*
		 * This method draws the tentacle from the itself in the direction specified.
		 */
		public bool DrawLine(Vector2 direction)
		{
			RaycastHit2D[] raycastHit = new RaycastHit2D[1];
			if (!_findConnectionPoint(direction, raycastHit))
				return false;
			
			Debug.Log("Success! Hit at (" + raycastHit[0].point.x + ", " + raycastHit[0].point.y + ")");
			_lineRenderer.enabled = true;

			Vector3[] positions = new Vector3[] {transform.position, raycastHit[0].point};
			_lineRenderer.SetPositions(positions);

			return true;
		}
	}
}