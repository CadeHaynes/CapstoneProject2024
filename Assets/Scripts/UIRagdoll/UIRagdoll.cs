using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class UIRagdoll : MonoBehaviour
    {
        Dictionary<string, GameObject> _bodySegments;

        /*
         * Visually apply the damage of the specified type, severity and location to
         * the player. This function will update the appearance of the UI ragdoll
         * with injury "stamps" or breaking or removing limbs.
         */
        void Damage(string damageType, float damageSeverity, string segmentDamaged = "random")
        {

        }
    }
}