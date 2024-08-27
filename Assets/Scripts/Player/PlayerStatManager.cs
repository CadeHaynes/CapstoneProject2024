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
        [SerializeField] public float CrosshairDistance;
        [SerializeField] public float MinimumThreshold;

        [Header("Detection Settings")]
        [SerializeField] public LayerMask ValidSwingingLayers;
        [SerializeField] public LayerMask ValidGrabbingLayers;
        [SerializeField] public LayerMask StabiliserLayers;
        [SerializeField] public LayerMask SwingingDetectableLayers;
        [SerializeField] public LayerMask GrabbingDetectableLayers;

        [Header("Generic Hook Settings")]
        [SerializeField] public float MaximumDistance;

        [Header("Movement Settings")]
        [SerializeField] public float MaximumSwingForce;
        [SerializeField] public float ExtensionRetractionZone;
        [SerializeField] public float ExtensionRetractionSpeed;
        [SerializeField] public float PerpendicularLaunchForce;
        [SerializeField] public float ParallelLaunchForce;

        [Header("Grabbing Settings")]
        [SerializeField] public float MaximumMoveForce;
        [SerializeField] public float MaximumLaunchForce;
        [SerializeField] public float SlowDownRate;
        [SerializeField] public float LockedInStrength;

        [Header("Lock Settings")]
        [SerializeField] public float MinimumFrequency;
        [SerializeField] public float MaximumFrequency;
        [SerializeField] public float FrequencyRateOfChange;
        [SerializeField] public float ChecksPerSegment;

        [Header("AnimationSettings")]
        [SerializeField] public int Resolution;
        [SerializeField] public float StraightenSpeed;
        [SerializeField] public AnimationCurve HookShape;
        [SerializeField] public float StartingSize;
        [SerializeField] public AnimationCurve ProgressionCurve;
        [SerializeField] public float ProgressionSpeed;
    }
}
