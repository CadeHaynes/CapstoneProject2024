using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth {
	public class LaserTurret : MonoBehaviour
	{
		private readonly Vector2 START_POINT = new Vector2(0.0f, 2.0f);

		[SerializeField] private bool _on = true;

		private LineRenderer _lineRenderer;
		private EdgeCollider2D _edgeCollider;
		LayerMask _layersToHit;

		public void Awake()
		{
			_lineRenderer = GetComponent<LineRenderer>();
			if (_lineRenderer == null)
				Debug.LogError("LineRenderer missing in LaserTurret!");

			_edgeCollider = GetComponent<EdgeCollider2D>();
			if (_edgeCollider == null)
				Debug.LogError("EdgeCollider2D missing in LaserTurret!");

			_layersToHit = LayerMask.GetMask("Player", "Hookable", "Interactable");
		}

		public void Update()
		{
			if (_on)
				_updateLaser();
		}

		/*
		 * Gets the end point of the laser.
		 */
		private Vector2 _getLaserEndPoint()
		{
			Vector2 origin = transform.TransformPoint(START_POINT);
			Vector2 direction = transform.up;
			
			RaycastHit2D hit = Physics2D.Raycast(origin, direction, Mathf.Infinity, _layersToHit);

			return transform.InverseTransformPoint(hit.point);
		}

		private void _startLaser()
		{
			_on = true;
			_lineRenderer.enabled = true;
		}

		private void _stopLaser()
		{
			_on = false;
			_lineRenderer.enabled = false;
		}

		private void _updateLaser()
		{
			//Vector2 startPoint = ;
			Vector2 endPoint = _getLaserEndPoint();

			List<Vector2> colliderPoints = new List<Vector2>() {START_POINT, endPoint};
			_edgeCollider.SetPoints(colliderPoints);
			
			Vector3[] linePositions = new Vector3[] {transform.TransformPoint(START_POINT), transform.TransformPoint(endPoint)};
			_lineRenderer.SetPositions(linePositions);
		}
	}
}