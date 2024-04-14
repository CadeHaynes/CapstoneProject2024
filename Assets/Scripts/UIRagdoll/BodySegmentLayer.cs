using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class BodySegmentLayer : MonoBehaviour
	{
		private Dictionary<string, Sprite> _sprites;
		private string _visibleSprite;
		//private bool _canBeDestroyed = true;
		private string _name;
		private BodySegment _bodySegment;
		private UIRagdoll _uiRagdoll;

		/*
		 * Visually injure this layer at a given location with the specified
		 * damage type and severity. Returns false if an injury could not be
		 * created. This funciton chooses an injury "stamp" based on the damage
		 * type and severity. Then, if the mask allows, it is placed at the given
		 * location.
		 * 
		 * If severe enough and/or if there are already many other stamps on this
		 * layer, the sprite will be updated (e.g. full skin will be broken, half
		 * skin will be destroyed, etc.).
		 */
		public bool AddInjury(string damageType, float damageSeverity, Vector2 injuryLocation)
		{
			Debug.Log("Layer \"" + _name + "\" injured with " + damageSeverity + " " + damageType +
				" damage at location (" + injuryLocation.x + "," + injuryLocation.y + ").");

			GameObject stampPrefab = _uiRagdoll.GetStampPrefab(damageType);
			GameObject stamp = Instantiate(stampPrefab);
			if (stamp != null)
			{
				Vector3 newPosition = transform.position;
				newPosition.x += injuryLocation.x;
				newPosition.y += injuryLocation.y;
				newPosition.z = -1;
				stamp.transform.position = newPosition;
				stamp.transform.rotation = transform.rotation;
				stamp.transform.parent = transform;
			}
			else
				Debug.LogError("Could not instantiate an injury stamp prefab of \"" + damageType + "\" type!");
			return true;
		}

		/*
		 * Sets _bodySegment and _uiRagdoll.
		 */
		public void SetParents(BodySegment parentBodySegment, UIRagdoll uiRagdoll)
		{
			_bodySegment = parentBodySegment;
			_uiRagdoll = uiRagdoll;
		}

		/*
		 * Changes which version of this layer is displayed (e.g. full, broken or
		 * destroyed).
		 */
		public bool SetSprite()
		{
			return false;
		}

		/*
		 * Called on the first frame when the script is enabled.
		 */
		public void Start()
		{
			_name = gameObject.name;
		}
	}
}