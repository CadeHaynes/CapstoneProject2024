using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerHealth
{
	public class HealthBar : MonoBehaviour
	{
		private Text _text;

		public void Awake()
		{
			_text = GetComponent<Text>();

			if (_text == null)
			{
				Debug.LogError("Text component could not be found in HealthBar!");
				return;
			}

			_text.text = "Health:";
		}

		public void UpdateHealthDisplay(float health)
		{
			int displayHealth = (int)health;
			_text.text = "Health: " + displayHealth.ToString();
		}
	}
}