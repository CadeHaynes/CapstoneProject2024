using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Environment {
	public abstract class Laser : MonoBehaviour
	{
		private LineRenderer _lineRenderer;
		private LayerMask _layersToHit;
		private Vector2 _startPoint;
		protected string _name = "Laser";
		protected bool _on = true;

		protected void _setParameters(string name, Vector2 startPoint, LayerMask layersToHit)
		{
			_name = name;
			_startPoint = startPoint;
			_layersToHit = layersToHit;
		}

		public void Awake()
		{
			_lineRenderer = GetComponent<LineRenderer>();
			if (_lineRenderer == null)
				Debug.LogError("LineRenderer missing in " + _name + "!");
		}

		/*
		* Gets the end point of the laser.
		*/
		protected Vector2 _getLaserEndPoint()
		{
			Vector2 origin = transform.TransformPoint(_getLaserStartPoint());
			Vector2 direction = transform.up;
			
			RaycastHit2D hit = Physics2D.Raycast(origin, direction, Mathf.Infinity, _layersToHit);

			return transform.InverseTransformPoint(hit.point);
		}

		protected Vector2 _getLaserStartPoint()
		{
			return _startPoint;
		}

		protected void _startLaser()
		{
			_on = true;
			_lineRenderer.enabled = true;
		}

		protected void _stopLaser()
		{
			_on = false;
			_lineRenderer.enabled = false;
		}

		protected void _updateLaserLine()
		{
			Vector2 startPoint = _getLaserStartPoint();
			Vector2 endPoint = _getLaserEndPoint();
			
			Vector3[] linePositions = new Vector3[] {transform.TransformPoint(startPoint), transform.TransformPoint(endPoint)};
			_lineRenderer.SetPositions(linePositions);
		}
	}
}