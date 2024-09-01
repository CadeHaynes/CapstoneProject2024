using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    /*
     * This class handles the behaviour of the crosshair.
     * The crosshair will be a set distance away from the player.
     * The crosshair will be visible while the player is not connected.
     * The crosshair will move with the aim input.
     */
    public class CrosshairController : MonoBehaviour
    {
        /*
         * These are to be used in the PlayerStat class
         * _crosshairDistance is the distance between the player ragdoll and the crosshair
         * _minimumInputThreshold is the minimum amount of input required to trigger an update
         */
        [SerializeField] private float _crosshairDistance;
        [SerializeField] private float _minimumInputThreshold;
        [SerializeField] private bool _useGrabAim;

        /*
         * _crosshair is a reference to the crosshair object
         * _inputReader is a reference to the InputReader script
         * _aim stores the last aim direction
         */
        [SerializeField] private Transform _crosshair;

        [SerializeField] private PlayerStatManager _stats;
        
        private InputReader _inputReader;

        private SpriteRenderer _spriteRenderer;

        private Vector2 _aim;

        private void Awake()
        {
            _inputReader = GetComponent<InputReader>();
            _spriteRenderer = _crosshair.gameObject.GetComponent<SpriteRenderer>();

            _crosshairDistance = _stats.CrosshairDistance;
            _minimumInputThreshold = _stats.MinimumThreshold;
        }

        private void Update()
        {
            UpdateAim();

            SetPosition();
        }

        /*
         * To be called by other classes to toggle the visibility of the crosshair.
         */
        public void SetVisibility(bool val)
        {
            _spriteRenderer.enabled = val;
        }

        /*
         * To set the position of the crosshair.
         * It is offset by the players current position.
         */
        private void SetPosition()
        {
            _crosshair.position = (Vector2)transform.position + _aim * _crosshairDistance;
        }
        
        /*
         * To set the aim direction of the crosshair.
         * This will be called every frame that there is an input from the user.
         * To ensure intentional movement, there is a minimum input threshold that must be met.
         */
        private void UpdateAim()
        {
            
            if (_useGrabAim)
            {
                if (_inputReader.InputData.GrabAim.magnitude > _minimumInputThreshold)
                {
                    _aim = _inputReader.InputData.GrabAim.normalized;
                }
            }
            else
            {
                if (_inputReader.InputData.SwingAim.magnitude > _minimumInputThreshold)
                {
                    _aim = _inputReader.InputData.SwingAim.normalized;
                }
            }
        }

        /*
         * Getter for the aim direction.
         * Used by other classes to determine which direction the player is aiming.
         */
        public Vector2 AimDirection
        {
            get { return _aim; }
        }
    }
}