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
		public float MAX_LASER_LENGTH = 200.0f;

		public void Awake()
		{
			_lineRenderer = GetComponent<LineRenderer>();
			if (_lineRenderer == null)
				Debug.LogError("LineRenderer missing in " + _name + "!");
		}

		public bool IsOn()
		{
			return _on;
		}

		protected void _setParameters(string name, Vector2 startPoint, LayerMask layersToHit)
		{
			_name = name;
			_startPoint = startPoint;
			_layersToHit = layersToHit;
		}

		/*
		* Gets the end point of the laser.
		*/
		protected Vector2 _getLaserEndPoint()
		{
			Vector2 origin = transform.TransformPoint(_getLaserStartPoint());
			Vector2 direction = transform.up;
			
			RaycastHit2D hit = Physics2D.Raycast(origin, direction, Mathf.Infinity, _layersToHit);

			Vector2 endPoint = transform.InverseTransformPoint(hit.point);
			Vector2 laserVector = endPoint - _getLaserStartPoint();
			if (laserVector.sqrMagnitude > MAX_LASER_LENGTH * MAX_LASER_LENGTH)
			{
				endPoint = _getLaserStartPoint() + laserVector.normalized * MAX_LASER_LENGTH;
			}

			return endPoint;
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

		public bool UpdateLaserLine()
		{
			Vector2 startPoint = _getLaserStartPoint();
			Vector2 endPoint = _getLaserEndPoint();
			
			Vector3[] linePositions = new Vector3[] {transform.TransformPoint(startPoint), transform.TransformPoint(endPoint)};

			Vector3[] previousPositions = new Vector3[_lineRenderer.positionCount];
			_lineRenderer.GetPositions(previousPositions);
			if (linePositions[0] != previousPositions[0] || linePositions[1] != previousPositions[1])
			{
				_lineRenderer.SetPositions(linePositions);
				return true;
			}

			return false;
		}
	}
}