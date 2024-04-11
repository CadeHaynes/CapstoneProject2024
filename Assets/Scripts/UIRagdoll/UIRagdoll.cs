using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class UIRagdoll : MonoBehaviour
	{
		[SerializeField] private string _testDamageType;
		[SerializeField] private float _testDamageSeverity;
		[SerializeField] private string _testDamageSegment;
		[SerializeField] private bool _testDamageReady;

		Dictionary<string, GameObject> _bodySegments;

		/*
		 * Visually apply the damage of the specified type, severity and location to
		 * the player. This function will update the appearance of the UI ragdoll
		 * with injury "stamps" or breaking or removing limbs.
		 */
		public void Damage(string damageType, float damageSeverity, string segmentDamaged = "random")
		{
			Debug.Log("Player damaged with " + damageType + " damage type to the " + segmentDamaged + " segment with " + damageSeverity + " damage.");
		}

		/*
		 * If ready, applies test damage based on _testDamage variables.
		 */
		private void _checkTestDamage()
		{
			if (_testDamageReady)
			{
				Damage(_testDamageType, _testDamageSeverity, _testDamageSegment);
				_resetTestDamageValues();
			}
		}

		/*
		 * Sets the _testDamage variables to their default values.
		 */
		private void _resetTestDamageValues() {
			_testDamageReady = false;
			_testDamageType = "blunt";
			_testDamageSeverity = 0.0f;
			_testDamageSegment = "random";
		}

		/*
		 * Called on the first frame when the script is enabled.
		 */
		void Start()
		{
			_resetTestDamageValues();
		}

		/*
		 * Called every frame.
		 * Applies test damage if ready.
		 */
		void Update()
		{
			_checkTestDamage();
		}
	}
}