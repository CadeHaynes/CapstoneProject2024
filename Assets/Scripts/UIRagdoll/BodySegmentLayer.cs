using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class BodySegmentLayer : MonoBehaviour
	{
		/*
		 * _sprites, _visibleSprite and _canBeDestroyed are not yet implemented.
		 * 
		 * The following fields are set during Start()
		 * 	_name is the name of this layer, e.g. "SkinLayer".
		 * 	_collider is the collision box for this layer.
		 * The following fields are set during SetParents()
		 * 	_bodySegment is the body segment for which this layer belongs, i.e. the parent.
		 * 	_uiRagdoll is the UIRagdoll for which this layer is a part of.
		 */
		//private Dictionary<string, Sprite> _sprites;
		//private string _visibleSprite;
		//private bool _canBeDestroyed = true;
		private string _name;
		private Collider2D _collider;
		private BodySegment _bodySegment;
		private UIRagdoll _uiRagdoll;

		/*
		 * Returns the name of this segment layer and the name of the parent segment.
		 * If there is no parent, returns just the name of this segment layer.
		 */
		private string _getFullName()
		{
			string name = "\"" + _name + "\" of ";

			if (_bodySegment != null)
				name += _bodySegment.GetFullName() + "\"";
			else
				name += "\"unknown body segment\"";

			return name;
		}

		/*
		 * Chooses a random location on this layer to place a stamp.
		 */
		private Vector2 _chooseStampLocation()
		{
			// Find random location within the collider bounds (world space)
			float x = Random.Range(_collider.bounds.min.x, _collider.bounds.max.x);
			float y = Random.Range(_collider.bounds.min.y, _collider.bounds.max.y);
			Vector2 location = new Vector2(x, y);
			
			// Snap location to be within the collider shape
			location = _collider.ClosestPoint(location);
			
			return location;
		}

		/*
		 * Visually injure this layer with the specified damage type and severity.
		 * This funciton chooses an injury "stamp" based on the damage type and
		 * severity. The location is chosen randomly within _collider.
		 * 
		 * If severe enough and/or if there are already many other stamps on this
		 * layer, the sprite will be updated (e.g. full skin will be broken, half
		 * skin will be destroyed, etc.).
		 * 
		 * First a stamp prefab is retrieved from _uiRagdoll based on damage type.
		 * Then it is instantiated. If successful, a location is chosen and the
		 * instance is moved to that location, with this layer as the parent.
		 */
		public void AddInjury(string damageType, float damageSeverity)
		{
			if (_uiRagdoll == null)
			{
				Debug.LogError("Tried to AddInjury() but _uiRagdoll is null for BodySegmentLayer " + _getFullName());
				return;
			}

			if (_uiRagdoll.PrintInjuryInformation)
				Debug.Log("Layer \"" + _name + "\" injured with " + damageSeverity + " " + damageType);
			
			GameObject stampPrefab = _uiRagdoll.GetStampPrefab(damageType);
			if (stampPrefab == null) {
				Debug.LogError("Could not get a stamp prefab of \"" + damageType + "\" type for BodySegmentLayer " + _getFullName());
				return;
			}
			
			GameObject stamp = Instantiate(stampPrefab);
			if (stamp == null) {
				Debug.LogError("Could not instantiate an injury stamp prefab of \"" + damageType + "\" type for BodySegmentLayer " + _getFullName());
				return;
			}
			
			Vector2 location = _chooseStampLocation();
			stamp.transform.position = new Vector3(location.x, location.y, -1);
			stamp.transform.rotation = transform.rotation;
			stamp.transform.parent = transform;
		}

		/*
		 * Sets _bodySegment and _uiRagdoll.
		 */
		public void SetParents(BodySegment parentBodySegment, UIRagdoll uiRagdoll)
		{
			_bodySegment = parentBodySegment;
			if (_bodySegment == null)
				Debug.LogError("Null parent BodySegment given for BodySegmentLayer " + _getFullName());

			_uiRagdoll = uiRagdoll;
			if (_uiRagdoll == null)
				Debug.LogError("Null UIRagdoll given for BodySegmentLayer " + _getFullName());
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
		 * 
		 * Sets _name to the GameObject name
		 * Sets _collider to the Collider2D component.
		 */
		public void Start()
		{
			_name = gameObject.name;
			
			_collider = GetComponent<Collider2D>();
			if (_collider == null)
				Debug.LogError("Could not find Collider2D for BodySegmentLayer " + _getFullName());
		}
	}
}