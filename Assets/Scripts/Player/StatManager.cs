using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class StatManager : MonoBehaviour
    {
        /*
         * This class is used to quickly edit the player stats
         */

        /*
         * _swingCrosshairDistance 
         */
        [Header("Crosshair Settings")]
        [SerializeField] private float _swingCrosshairDistance;
        [SerializeField] private float _grabCrosshairDistance;

        [Header("Hook Settings")]

        [Header("Movement Settings")]
        [SerializeField] private LayerMask _validSwingConnectionLayers;
        [SerializeField] private LayerMask _detectableSwingLayers;
        [SerializeField] private float _maximumSwingReach;
        [SerializeField] private float _maximumSwingForce;
        [SerializeField] private float _extensionRetractionZone;
        [SerializeField] private float _extensionRetractionSpeed;
        [SerializeField] private float _launchForce;
        [SerializeField] private float _speedCap;

        [Header("Grab Settings")]
        [SerializeField] private LayerMask _validGrabConnectionLayers;
        [SerializeField] private LayerMask _detectableGrabLayers;
        [SerializeField] private float _maximumGrabReach;
        [SerializeField] private float _maximumGrabForce;
        [SerializeField] private float _maximumThrowForce;
        [SerializeField] private float _lockedInStrength;
        [SerializeField] private float _slowDownRate;
        [SerializeField] private float _distanceBeforeBreak;
        [SerializeField] private float _grabConeAngleRange;
        [SerializeField] private int _grabConeRayCount;

        [Header("Lock Settings")]
        [SerializeField] private LayerMask _stabiliserConnectionLayers;
        [SerializeField] private float _minimumFrequency;
        [SerializeField] private float _maximumFrequency;
        [SerializeField] private float _frequencyRateOfChange;
        [SerializeField] private float _checksPerSegment;

        [Header("Mass Settings")]
        [SerializeField] private Rigidbody2D[] _bodyParts;

        private float _playerMass;

        private void Awake()
        {
            _playerMass = 0;
            foreach (Rigidbody2D rb in _bodyParts)
            {
                _playerMass += rb.mass;
            }
        }

        /*
         * public getters to be called by classes
         */
        public float SwingCrosshairDistance { get { return _swingCrosshairDistance; } }
        public float GrabCrosshairDistance { get { return _grabCrosshairDistance; } }

        public LayerMask ValidSwingConnectionLayers { get { return _validSwingConnectionLayers; } }
        public LayerMask DetectableSwingLayers { get { return _detectableSwingLayers; } }
        public float MaximumSwingReach { get { return _maximumSwingReach; } }
        public float MaximumSwingForce { get { return _maximumSwingForce; } }
        public float ExtensionRetractionZone { get { return _extensionRetractionZone; } }
        public float ExtensionRetractionSpeed { get { return _extensionRetractionSpeed; } }
        public float LaunchForce { get { return _launchForce; } }
        public float SpeedCap { get { return _speedCap; } }

        public LayerMask ValidGrabConnectionLayers { get { return _validGrabConnectionLayers; } }
        public LayerMask DetectableGrabLayers { get { return _detectableGrabLayers; } }
        public float MaximumGrabReach { get { return _maximumGrabReach; } }
        public float MaximumGrabForce { get { return _maximumGrabForce; } }
        public float MaximumThrowForce { get { return _maximumThrowForce; } }
        public float GrabConeAngleRange { get { return _grabConeAngleRange; } }
        public int GrabConeRayCount { get { return _grabConeRayCount; } }
        public float LockedInStrength { get { return _lockedInStrength; } }
        public float SlowDownRate { get { return _slowDownRate; } }
        public float BreakDistance {  get { return _distanceBeforeBreak; } }

        public LayerMask StabiliserConnectionLayers { get { return _stabiliserConnectionLayers; } }
        public float MinimumFrequency { get { return _minimumFrequency; } }
        public float MaximumFrequency { get { return _maximumFrequency; } }
        public float FrequencyRateOfChange { get { return _frequencyRateOfChange; } }
        public float ChecksPerSegment { get { return _checksPerSegment; } }

        public float PlayerMass {  get { return _playerMass; } }
    }
}
