using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class UIRagdoll : MonoBehaviour
	{
		/*
		 * An array of the names of all body segments as they are named in the unity hierarchy and
		 * 	how they should be named in the dictionary _bodySegments.
		 */
		[SerializeField] private string[] _bodySegmentNames;

		/*
		 * _testDamage variables can be set in the editor to test applying damage to the player.
		 * _bodySegments is a dictionary of all segments (e.g. LeftLowerLeg, RightHand, Head, Torso, etc.).
		 */
		[SerializeField] private string _testDamageType;
		[SerializeField] private float _testDamageSeverity;
		[SerializeField] private string _testDamageSegment;
		[SerializeField] private bool _testDamageReady;

		private Dictionary<string, BodySegment> _bodySegments;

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
		private void _resetTestDamageValues()
		{
			_testDamageReady = false;
			_testDamageType = "blunt";
			_testDamageSeverity = 0.0f;
			_testDamageSegment = "random";
		}

		/*
		 * Fills the dictionary _bodySegments with all body segments (left lower leg, head, etc.).
		 */
		private void _findBodySegments()
		{
			_bodySegments = new Dictionary<string, BodySegment>();
			foreach (string name in _bodySegmentNames)
			{
				Transform segmentTransform = transform.Find(name);
				if (segmentTransform != null)
				{
					GameObject segmentObject = segmentTransform.gameObject;
					if (segmentObject != null)
					{
						BodySegment segmentBodySegment = segmentObject.GetComponent<BodySegment>();
						if (segmentBodySegment != null)
							_bodySegments[name] = segmentBodySegment;
						else
							Debug.LogError("Could not get BodySegment from GameObject for body segment \"" + name + "\"!");
					}
					else
						Debug.LogError("Could not get GameObject from Transform for body segment \"" + name + "\"!");
				}
				else
					Debug.LogError("Body segment \"" + name + "\" was not found!");
			}
		}

		/*
		 * Called on the first frame when the script is enabled.
		 */
		void Start()
		{
			_resetTestDamageValues();
			_findBodySegments();
			foreach (KeyValuePair<string, BodySegment> segment in _bodySegments)
			{
				segment.Value.Injure("blunt", 4.3f);
			}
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