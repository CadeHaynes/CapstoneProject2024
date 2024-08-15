using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Environment {
	public class LaserTurret : Laser
	{
		[SerializeField] private GameObject _endParticles;
		[SerializeField] private GameObject _midParticles;
		[SerializeField] private float MID_PARTICLE_STRIDE;
		[SerializeField] private float FORCE;
		private EdgeCollider2D _edgeCollider;
		private List<GameObject> _midParticleObjects;
		private GameObject _endParticleObject = null;
		private PlayerHealth.Hazard _hazard;

		public new void Awake()
		{
			_setParameters("LaserTurret", new Vector2(0.0f, 2.0f), LayerMask.GetMask("Player", "Hookable", "Interactable"));
			base.Awake();
			
			_edgeCollider = GetComponent<EdgeCollider2D>();
			if (_edgeCollider == null)
				Debug.LogError("EdgeCollider2D missing in " + _name + "!");

			_hazard = GetComponent<PlayerHealth.Hazard>();
			if (_hazard == null)
				Debug.LogError("Hazard missing in " + _name + "!");
		}

		public void Start()
		{
			_midParticleObjects = new List<GameObject>();
			UpdateLaserLine();
			_updateLaserCollider();
			_updateLaserParticles();
		}

		public void Update()
		{
			if (_on)
			{
				if (UpdateLaserLine())
				{
					//_updateLaserCollider();
					_updateLaserParticles();
				}
			}
		}

		private void _updateLaserCollider()
		{
			Vector2 startPoint = _getLaserStartPoint();
			Vector2 endPoint = _getLaserEndPoint();

			List<Vector2> colliderPoints = new List<Vector2>() {startPoint, endPoint};
			_edgeCollider.SetPoints(colliderPoints);

			_hazard.Force = (endPoint - startPoint).normalized * FORCE;
		}

		private void _updateLaserParticles()
		{
			Transform particleParent = transform.Find("Particles");
			/*Transform[] children = new Transform[particleParent.childCount];
			for (int i = 0; i < particleParent.childCount; i++)
			{
				children[i] = particleParent.GetChild(i);
			}
			for (int i = 0; i < particleParent.childCount; i++)
			{
				Destroy(children[i].gameObject);
			}*/

			Vector2 startPoint = _getLaserStartPoint();
			Vector2 endPoint = _getLaserEndPoint();
			Vector2 particleStride = (endPoint - startPoint).normalized * MID_PARTICLE_STRIDE;

			int strideCount = (int)((endPoint - startPoint).magnitude / MID_PARTICLE_STRIDE);
			for (int i = 0; i < strideCount; i++)
			{
				Vector3 point = particleParent.TransformPoint(startPoint + particleStride * i);
				if (_midParticleObjects.Count <= i)
				{
					_midParticleObjects.Add(Instantiate(_midParticles, point, particleParent.rotation, particleParent));
				}
				else
				{
					_midParticleObjects[i].SetActive(true);
					_midParticleObjects[i].transform.position = point;
				}
				//Instantiate(_midParticles, particleParent.TransformPoint(point), particleParent.rotation, particleParent);
			}
			if (strideCount < _midParticleObjects.Count)
			{
				for (int i = strideCount; i < _midParticleObjects.Count; i++)
				{
					_midParticleObjects[i].SetActive(false);
				}
			}

			if (_endParticleObject == null)
			{
				_endParticleObject = Instantiate(_endParticles, particleParent.TransformPoint(endPoint), particleParent.rotation * Quaternion.Euler(0.0f, 0.0f, 180.0f), particleParent);
			}
			else
			{
				_endParticleObject.transform.position = particleParent.TransformPoint(endPoint);
			}
		}
	}
}