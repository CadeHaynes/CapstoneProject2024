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
		private Vector2[] _tentacleDirections;

		public void Start()
		{
			_createTentacles();
		}

		/*
		 * Extends the tentacle after the tentacle index given.
		 * 
		 * If -1 is passed, tentacle 0 is extended.
		 */
		public void ExtendNextTentacle(int tentacleFinished)
		{
			int index = tentacleFinished + 1;
			if (index >= NUMBER_OF_TENTACLES)
				return;
			
			//_tentacles[index].Extend(_tentacleDirections[index], ExtendNextTentacle, index);
			_tentacles[index].Extend(_tentacleDirections[index], null, 0);
			ExtendNextTentacle(index);
		}

		/*
		 * Makes the tentacles extend from itself and attach to the walls.
		 *
		 * The tentacles will continue to be seen until RetractTentacles() has been called.
		 */
		public void ExtendTentacles()
		{
			_tentacleDirections = _getDirections();
			ExtendNextTentacle(-1);
		}

		/*
		 * Makes the tentacles stop rendering.
		 */
		public void RetractTentacles()
		{
			for (int i = 0; i < NUMBER_OF_TENTACLES; i++)
			{
				_tentacles[i].Cease();
			}
		}

		/*
		 * Creates the tentacle gameObjects
		 */
		private void _createTentacles()
		{
			_tentacles = new TentacleRenderer[NUMBER_OF_TENTACLES];
			for (int i = 0; i < NUMBER_OF_TENTACLES; i++)
			{
				GameObject newTentacle = Instantiate(_tentaclePrefab, transform);
				
				_tentacles[i] = newTentacle.GetComponent<TentacleRenderer>();
				
				if (_tentacles[i] == null)
					Debug.LogError("Could not get script component of newly created tentacle for StationaryTentacles!");
			}
		}

		/*
		 * Gets random directions roughly evenly spaced around each other.
		 * 
		 * The number of directions is NUMBER_OF_TENTACLES.
		 */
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