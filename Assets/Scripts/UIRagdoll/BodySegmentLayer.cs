using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class BodySegmentLayer : MonoBehaviour
    {
        Dictionary<string, Sprite> _sprites;
        string _visibleSprite;
        Sprite[] _injuryStamps;
        bool _canBeDestroyed = true;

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
        bool AddInjury(string damageType, float damageSeverity, Vector2 injuryLocation)
        {
            return false;
        }

        /*
         * Changes which version of this layer is displayed (e.g. full, broken or
         * destroyed).
         */
        bool SetSprite()
        {
            return false;
        }
    }
}