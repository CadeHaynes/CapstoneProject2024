using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class BodySegmentLayer : MonoBehaviour
	{
		private Dictionary<string, Sprite> _sprites;
		private string _visibleSprite;
		private Sprite[] _injuryStamps;
		private bool _canBeDestroyed = true;
		private string _name;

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
			return true;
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