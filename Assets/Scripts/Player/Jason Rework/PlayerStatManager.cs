using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    /*
     * The purpose of this class is to allow for easy editing of the player values.
     */
    public class PlayerStatManager : MonoBehaviour
    {
        [Header("Crosshair Settings")]
        /*
         * _crosshairDistance is the distance between the player ragdoll and the crosshair
         * _minimumInputThreshold is the minimum amount of input required to trigger an update
         */
        [SerializeField] private float _crosshairDistance;
        [SerializeField] private float _minimumThreshold;
    }
}
