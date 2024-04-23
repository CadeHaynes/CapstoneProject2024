using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class UIRagdoll : MonoBehaviour
	{
		/*
		 * _bodySegmentNames includes the names of all body segments as they are named in the unity hierarchy and
		 * how they should be named in the dictionary _bodySegments.
		 * 
		 * _randomInjurySegments includes the names of body segments allowed to be chosen randomly for injuries.
		 */
		private static readonly string[] _bodySegmentNames = {
			"Torso",
			"Head",
			"Right Upper Arm",
			"Right Lower Arm",
			"Right Hand",
			"Left Upper Arm",
			"Left Lower Arm",
			"Left Hand",
			"Right Upper Leg",
			"Right Lower Leg",
			"Right Foot",
			"Left Upper Leg",
			"Left Lower Leg",
			"Left Foot"
		};

		private static readonly string[] _randomInjurySegments = {
			"Torso",
			"Right Upper Leg",
			"Right Lower Leg",
			"Left Upper Leg",
			"Left Lower Leg",
			"Right Upper Arm",
			"Left Upper Arm"
		};

		/*
		 * _testDamage* variables can be set in the editor to test applying damage to the player.
		 * _injuryStamps* variables are the possible injury stamp prefabs for each damage type.
		 */
		[SerializeField] private string _testDamageType;
		[SerializeField] private float _testDamageSeverity;
		[SerializeField] private string _testDamageSegment;
		[SerializeField] private bool _testDamageReady;
		[SerializeField] private GameObject[] _injuryStampsProjectile;
		[SerializeField] private GameObject[] _injuryStampsSlash;

		/*
		 * _bodySegments is a dictionary of all segments (e.g. LeftLowerLeg, RightHand, Head, Torso, etc.).
		 */
		private Dictionary<string, BodySegment> _bodySegments;

		/*
		 * Set to true in the inspector to display information about damage taken in the console.
		 */
		public bool PrintInjuryInformation = false;

		/*
		 * Visually apply the damage of the specified type, severity and body segment
		 * to the player. This function will update the appearance of the UI ragdoll
		 * with injury "stamps" or break or remove limbs.
		 * 
		 * Breaking or removing limbs is not yet implemented.
		 * 
		 * First checks if the given body segment exists. If it is "Random", chooses
		 * a random segment. If it is invalid, gives an error. Then Injure() is called
		 * on the segment.
		 */
		public void Damage(PlayerHealth.Damage damage, string segmentDamaged = "Random")
		{
			if (PrintInjuryInformation)
				Debug.Log("Player damaged with " + damage.Type + " damage type to the " + segmentDamaged + " segment with " + damage.Severity + " damage.");

			if (!_bodySegments.ContainsKey(segmentDamaged))
			{
				if (segmentDamaged == "Random")
					segmentDamaged = _chooseRandomSegment();
				else
				{
					Debug.LogError("Player was damaged with unknown segment: \"" + segmentDamaged + "\"!");
					return;
				}
			}

			_bodySegments[segmentDamaged].Injure(damage);
		}

		/*
		 * Chooses a random body segment and returns the name of it.
		 */
		private string _chooseRandomSegment()
		{
			return _randomInjurySegments[Random.Range(0, _randomInjurySegments.Length)];
		}

		/*
		 * If the ready option is checked in the inspector, applies test damage based on _testDamage variables.
		 */
		private void _checkTestDamage()
		{
			if (_testDamageReady)
			{
				Damage(new PlayerHealth.Damage(_testDamageSeverity, _testDamageType), _testDamageSegment);
				_testDamageReady = false;
			}
		}

		/*
		 * Sets the _testDamage variables to their default values.
		 */
		private void _resetTestDamageValues()
		{
			_testDamageReady = false;
			_testDamageType = "projectile";
			_testDamageSeverity = 0.0f;
			_testDamageSegment = "Random";
		}

		/*
		 * Fills the dictionary _bodySegments with all body segments (left lower leg, head, etc.).
		 *
		 * Creates a new Dictionary for _bodySegments. Then for each segment name in _bodySegmentNames,
		 * sets _bodySegments[name] to transform.Find(name).gameObject.GetComponent<BodySegment>().
		 * This is done in stages to check for null before accessing each member. Errors are logged
		 * if null is found.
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
						{
							_bodySegments[name] = segmentBodySegment;
							segmentBodySegment.SetParentUIRagdoll(this);
						}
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
		 * Get a random stamp prefab for a given damage type.
		 */
		public GameObject GetStampPrefab(string damageType)
		{
			switch (damageType)
			{
				case "projectile":
					if (_injuryStampsProjectile.Length < 1)
					{
						Debug.LogError("Trying to get projectile stamp prefab, but the array is empty!");
						return null;
					}
					return _injuryStampsProjectile[Random.Range(0, _injuryStampsProjectile.Length)];
				case "slash":
					if (_injuryStampsSlash.Length < 1)
					{
						Debug.LogError("Trying to get slash stamp prefab, but the array is empty!");
						return null;
					}
					return _injuryStampsSlash[Random.Range(0, _injuryStampsSlash.Length)];
				default:
					Debug.LogError("Error trying to get stamp sprite for unknown damage type \"" + damageType + "\"!");
					return null;
			}
		}

		/*
		 * Called on the first frame when the script is enabled.
		 * 
		 * Resets the _testDamage values to their default values.
		 * Fills _bodySegments from objects in the hierarchy that match _bodySegmentNames.
		 */
		public void Start()
		{
			_resetTestDamageValues();
			_findBodySegments();
		}

		/*
		 * Called every frame.
		 * 
		 * Applies test damage, if the ready option is checked in the inspector.
		 */
		public void Update()
		{
			_checkTestDamage();
		}
	}
}