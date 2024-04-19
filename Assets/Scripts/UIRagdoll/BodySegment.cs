using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class BodySegment : MonoBehaviour
	{
		/*
		 * _layerNames contains the names of BodySegmentLayer objects to be found as children of this object.
		 * It is in the order that the BodySegmentLayers should be put in _layers.
		 */
		private static readonly string[] _layerNames = {
			"LayerBone",
			"LayerFlesh",
			"LayerSkin"
		};

		/*
		 * _connectedSegment is a segment attached to this segment.
		 */
		[SerializeField] private BodySegment _connectedSegment;

		/*
		 * _name is the name of this body segment. It is equal to the GameObject's name.
		 * _layers is an array of the layers of this segment (e.g. Skin, Flesh, Bone). The
		 * first element (0) is the inner layer (e.g. Bone) and the last element (e.g. 2)
		 * is the outer layer (e.g. Skin).
		 * _layersExposed is a list of the layers which are available to be injured.
		 * _uiRagdoll is the parent ragdoll that this body segment is a part of.
		 */
		private string _name;
		private List<BodySegmentLayer> _layers;
		private List<int> _layersExposed;
		private UIRagdoll _uiRagdoll;

		/*
		 * Add an injury to this limb with the specified type and severity.
		 * This function will choose one of three options:
		 * 	Choose a random exposed layer to apply an injury to.
		 * 	
		 * 	If severe enough, break the segment (i.e. broken leg in half). Change
		 * 	the sprite for each layer. Would also remove any connected segment.
		 * 	
		 * 	If severe enough, remove the segment completely (i.e. arm ripped clean
		 * 	off). Change the sprite for each layer. Would also remove any connected
		 * 	segment.
		 * Currently, only the first option is implemented.
		 */
		public void Injure(string damageType, float damageSeverity)
		{
			if (_uiRagdoll == null)
			{
				Debug.LogError("Trying to injure BodySegment " + GetFullName() + " but _uiRagdoll is null!");
				return;
			}

			if (_uiRagdoll.PrintInjuryInformation)
				Debug.Log("Body segment \"" + _name + "\" took " + damageSeverity + " " + damageType + " damage.");

			int layerIndex = _layersExposed[Random.Range(0, _layersExposed.Count)];
			_layers[layerIndex].AddInjury(damageType, damageSeverity);
		}

		/*
		 * Sets _uiRagdoll and sets the parents (the UIRagdoll and this BodySegment)
		 * to all layers.
		 */
		public void SetParentUIRagdoll(UIRagdoll parentUIRagdoll)
		{
			_uiRagdoll = parentUIRagdoll;
			
			if (_uiRagdoll == null)
				Debug.LogError("Null parent UIRagdoll given for BodySegment " + GetFullName());
			else
				foreach (BodySegmentLayer layer in _layers)
					layer.SetParents(this, _uiRagdoll);
		}

		/*
		 * Fills _layers with the BodySegmentLayers.
		 * 
		 * Creates a new List for _layers. Then for each layer name in _layerNames, adds
		 * 	transform.Find(name).gameObject.GetComponent<BodySegmentLayer>() to _layers.
		 * 	This is done in stages to check for null before accessing each member. Errors
		 * 	are logged if null is found. It is allowed for some layers to be missing.
		 * 	An error is logged if no layers were found at all.
		 */
		private void _findLayers()
		{
			_layers = new List<BodySegmentLayer>();
			foreach (string name in _layerNames)
			{
				Transform layerTransform = transform.Find(name);
				if (layerTransform != null)
				{
					GameObject layerObject = layerTransform.gameObject;
					if (layerObject != null)
					{
						BodySegmentLayer layerBodySegmentLayer = layerObject.GetComponent<BodySegmentLayer>();
						if (layerBodySegmentLayer != null)
						{
							_layers.Add(layerBodySegmentLayer);
						}
						else
							Debug.LogError("Could not get BodySegmentLayer from GameObject for layer \"" + name + "\"!");
					}
					else
						Debug.LogError("Could not get GameObject from Transform for layer \"" + name + "\"!");
				}
			}

			if (_layers.Count == 0)
				Debug.LogError("No layers found for body segment \"" + _name + "\"!");
		}

		/*
		 * Visually break this segment in half. Updates the sprite of all layers to
		 * be broken in half and removes any connected segment.
		 * 
		 * This is not yet implemented.
		 */
		private void _breakSegment()
		{

		}
		
		/*
		 * Removes this segment completely. This function will also remove any
		 * connected segment.
		 * 
		 * This is not yet implemented.
		 */
		private void _removeSegment()
		{

		}

		/*
		 * Returns the name of this body segment.
		 */
		public string GetFullName()
		{
			return "\"" + _name + "\"";
		}

		/*
		 * Called on the first frame when the script is enabled.
		 * 
		 * Sets _name to the GameObject's name.
		 * Finds all layers in the object hierarchy to fill _layers.
		 * Sets the outermost layer to be the only exposed layer.
		 */
		public void Start()
		{
			_name = gameObject.name;
			
			_findLayers();
			_layersExposed = new List<int>();
			_layersExposed.Add(_layers.Count - 1);
		}
	}
}
 