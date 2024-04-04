using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class BodySegment : MonoBehaviour
    {
        Dictionary<string, BodySegmentLayer> _displayLayers;
        BodySegment _connectedSegment;

        /*
         * Add a visual injury to this limb with the specified type and severity.
         * This function will choose one of three options:
         *  - Choose a location on the limb to place an injury "stamp", then apply
         *    it to a layer. Try to add the injury to each layer until successful.
         *    If not, try again with the default location.
         *  - If severe enough, break the segment (i.e. broken leg in half). Change
         *    the sprite for each layer. Would also remove any connected segment.
         *  - If severe enough, remove the segment (i.e. arm ripped clean off).
         *    Change the sprite for each layer. Would also remove any connected
         *    segment.
         */
        void Injure(string damageType, float damageSeverity)
        {

        }

        /*
         * Visually break this segment in half. Updates the sprite of all layers to
         * be broken in half and removes any connected segment.
         */
        void _breakSegment()
        {

        }

        /*
         * Removes this segment completely. This function will also remove any
         * connected segment.
         */
        void _removeSegment()
        {

        }
    }
}