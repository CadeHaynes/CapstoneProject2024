using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class BodySegment : MonoBehaviour
	{
		/*
		 * _connectedSegment is a segment attached to this segment.
		 * _displayLayers is an array of the layers of this segment (e.g. skin, flesh, bone). The
		 * 	first element (0) is the inner layer (e.g. bone) and the last element (e.g. 2) is the
		 * 	outer layer (e.g. skin).
		 */
		[SerializeField] private BodySegment _connectedSegment;
		[SerializeField] private BodySegmentLayer[] _displayLayers;

		/*
		 * _name is the name of this body segment. It is equal to the GameObject's name.
		 */
		private string _name;

		/*
		 * Add a visual injury to this limb with the specified type and severity.
		 * This function will choose one of three options:
		 * 	Choose a location on the limb to place an injury "stamp", then apply
		 * 	it to a layer. Try to add the injury to each layer until successful.
		 * 	If not, try again with the default location.
		 * 	If severe enough, break the segment (i.e. broken leg in half). Change
		 * 	the sprite for each layer. Would also remove any connected segment.
		 * 	If severe enough, remove the segment (i.e. arm ripped clean off).
		 * 	Change the sprite for each layer. Would also remove any connected
		 * 	segment.
		 */
		public void Injure(string damageType, float damageSeverity)
		{
			Debug.Log("Body segment \"" + _name + "\" was damaged with " + damageSeverity + " damage of \"" + damageType + "\" type.");
		}

		/*
		 * Visually break this segment in half. Updates the sprite of all layers to
		 * be broken in half and removes any connected segment.
		 */
		private void _breakSegment()
		{

		}
		
		/*
		 * Removes this segment completely. This function will also remove any
		 * connected segment.
		 */
		private void _removeSegment()
		{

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
 