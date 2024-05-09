using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tentacle {
	public class StationaryTentacles : MonoBehaviour
	{
		public GameObject _tentaclePrefab;

		private const int NUMBER_OF_TENTACLES = 4;
		private const float RANDOM_ANGLE_RANGE = 0.5f;

		private TentacleRenderer[] _tentacles;

		public void Start()
		{
			DrawTentacles();
		}

		/*
		 * Creates and draws tentacles in random direction to hold the player stationary in the air.
		 */
		public void DrawTentacles()
		{
			// Create the tentacles
			_tentacles = new TentacleRenderer[NUMBER_OF_TENTACLES];
			for (int i = 0; i < NUMBER_OF_TENTACLES; i++)
			{
				GameObject newTentacle = Instantiate(_tentaclePrefab, transform, true);
				
				_tentacles[i] = newTentacle.GetComponent<TentacleRenderer>();
				
				if (_tentacles[i] == null)
					Debug.LogError("Could not get script component of newly created tentacle for StationaryTentacles!");
			}

			// Get the directions
			Vector2[] directions = _getDirections();
			
			// Draw the tentacles
			for (int i = 0; i < NUMBER_OF_TENTACLES; i++)
			{
				_tentacles[i].DrawLine(directions[i]);
			}
		}

		private Vector2[] _getDirections()
		{
			Vector2[] points = new Vector2[NUMBER_OF_TENTACLES];
			
			float angle = (2 * Mathf.PI) / (float)NUMBER_OF_TENTACLES;
			float startingAngle = Random.Range(0.0f, 2 * Mathf.PI);
			for (int i = 0; i < NUMBER_OF_TENTACLES; i++)
			{
				float currentAngle = (float)i * angle + startingAngle;
				currentAngle = Random.Range(currentAngle - RANDOM_ANGLE_RANGE, currentAngle + RANDOM_ANGLE_RANGE);
				
				float x = Mathf.Cos(currentAngle);
				float y = Mathf.Sin(currentAngle);
				
				points[i] = new Vector2(x, y);
			}

			return points;
		}
	}
}