using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
	public class PlayerHealthEffects : MonoBehaviour
	{
		[SerializeField] private GameObject _bloodParticlesPrefab;

		public void SprayBlood()
		{
			Instantiate(_bloodParticlesPrefab, transform);
		}

		public void Zoom()
		{

		}
	}
}
