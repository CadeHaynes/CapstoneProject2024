using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tentacle {
	public delegate void TentacleCompleteCallback(int id);

	public class TentacleRenderer : MonoBehaviour
	{
		/*
		 * _maxReach is the maximum distance that the tentacle can reach.
		 * _stickyLayer is the layer that this tentacle can attach to.
		 */
		public float _maxReach;
		public LayerMask _stickyLayer;

		/*
		 * LENGTH_INCREMENT is the amount that the tentacle is extended each FixedUpdate().
		 */
		private const float LENGTH_INCREMENT = 3.0f;

		/*
		 * _lineRenderer is used for drawing the tentacle.
		 */
		private LineRenderer _lineRenderer;

		/*
		 * _filter determines which objects can be hit with the tentacle.
		 * _contactPoint is where this tentacle is reaching towards.
		 * _extend is true when extending or extended and false otherwise.
		 * _moving is true when _currentMaxLength is still changing.
		 * _currentMaxLength is the current length of this tentacle.
		 * _callbackCompleted(int) is the method that this tentacle should call once it's finished
		 * extending.
		 * _callbackId is the value passed to _callbackCompleted so that the owner of the method
		 * knows which tentacle this is.
		 */
		private ContactFilter2D _filter;
		private Vector2 _contactPoint;
		private bool _extend = false;
		private bool _moving = false;
		private float _currentMaxLength;
		private TentacleCompleteCallback _callbackCompleted;
		private int _callbackId;

		/*
		 *
		 */
		public void Awake()
		{
			_lineRenderer = GetComponent<LineRenderer>();
			if (_lineRenderer == null)
				Debug.LogError("Line renderer component not found in Tentacle!");

			_filter = new ContactFilter2D();
			_filter.SetLayerMask(_stickyLayer);
		}

		/*
		 * FixedUpdate() is called in a consistent interval by the engine.
		 * 
		 * If this tentacle should be extended or extending, the line is updated.
		 * If this tentacle is extending, increment the length of it towards the connection point.
		 */
		public void FixedUpdate()
		{
			if (_extend)
			{
				if (_moving)
					_currentMaxLength += LENGTH_INCREMENT;
				
				_updateLine();
			}
		}

		/*
		 * Begins the process of extending this tentacle in a direction.
		 * 
		 * callbackCompleted is called with the parameter callbackID when the extension is complete.
		 * Returns true if a contact point is found or if it is already extended.
		 * Returns false if no contact point is found.
		 */
		public bool Extend(Vector2 direction, TentacleCompleteCallback callbackCompleted, int callbackId)
		{
			if (_extend == false)
			{
				_extend = true;
				_moving = true;
				_currentMaxLength = 0.0f;
				_callbackCompleted = callbackCompleted;
				_callbackId = callbackId;

				RaycastHit2D raycastHit = new RaycastHit2D();
				if (_findConnectionPoint(direction, ref raycastHit))
				{
					_contactPoint = raycastHit.point;
					return true;
				}

				return false;
			}
			return true;
		}

		/*
		 * Stops rendering this tentacle until it is extended again.
		 */
		public void Cease()
		{
			_extend = false;
			_moving = false;
			_lineRenderer.enabled = false;
		}

		/*
		 * Tries to find a valid connection point in the given direction.
		 * 
		 * Returns whether or not a point was found.
		 * Note that it will be limited by _maxReach.
		 * raycastHit is set to the connection point if found.
		 */
		private bool _findConnectionPoint(Vector2 direction, ref RaycastHit2D raycastHit)
		{
			RaycastHit2D[] hits = new RaycastHit2D[1];

			if (Physics2D.Raycast(transform.position, direction, _filter, hits, _maxReach) > 0)
			{
				raycastHit = hits[0];
				return true;
			}
			else
				return false;
		}
		
		/*
		 * Calculates the start and end points of the line and sets those points within
		 * the _lineRenderer.
		 * 
		 * The endPoint is clamped to _currentMaxLength if it is still extending.
		 * If still extending and the endPoint, after being clamped, was unchanged, it is no longer extending.
		 * 
		 * The line is updated to be from the transform position to the endPoint.
		 */
		private void _updateLine()
		{
			Vector2 endPoint = _contactPoint;
			Vector2 tentacleBase = new Vector2(transform.position.x, transform.position.y);

			if (_moving)
			{
				Vector2 originalRelativeEndPoint = endPoint - tentacleBase;
				Vector2 clampedRelativeEndPoint = Vector2.ClampMagnitude(originalRelativeEndPoint, _currentMaxLength);
				endPoint = clampedRelativeEndPoint + tentacleBase;

				if (clampedRelativeEndPoint.sqrMagnitude >= originalRelativeEndPoint.sqrMagnitude)
				{
					_moving = false;
					if (_callbackCompleted != null)
						_callbackCompleted(_callbackId);
				}
			}

			Vector3[] positions = new Vector3[] {tentacleBase, endPoint};
			
			_lineRenderer.enabled = true;
			_lineRenderer.SetPositions(positions);
		}
	}
}