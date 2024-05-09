using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

namespace Tentacle
{
    public class TentacleHandler : MonoBehaviour
    {
        [Header("External References")]
        /*
         * External Components
         * To be defined in the inspector.
         * _inputReader is a reference to the object that reads the player's inputs.
         */
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private ForceIndicatorHandler _forceIndicator;
        [SerializeField] private StationaryTentacles _stationaryTentacles;

        [Header("Tentacle Stats")]
        /*
         * Customisable Attributes
         * To be defined in the Inspector
         * _maxReach refers to the maximum distance the tentacle can reach.
         */
        [SerializeField] private float _maxReach;

        /*
         * External Components
         */
        private LineRenderer _lineRenderer;
        private MovementHandler _movementHandler;
        private AttackHandler _attackHandler;

        /*
         * Data Variables
         * _aimDirection refers to the direction from the players current position to the mouse position.
         * _connectionPoint refers to the point detected for a successful tentacle grab.
         */
        private Vector2 _aimDirection;
        private Vector2 _connectionPoint;
        private GameObject _connectedObject;

        /*
         * State Variables
         * _isAttacking is active when the player is holding right click and wants to perform an attacking action.
         */
        private bool _isAttacking;

        //Getter for the _inputReader component.
        public InputReader InputReader
        {
            get { return _inputReader; }
        }

        //Getter for the _forceIndicator component.
        public ForceIndicatorHandler ForceIndicator
        { 
            get { return _forceIndicator; } 
        }

        //Getter for the _aimDirection variable.
        public Vector2 AimDirection
        {
            get { return _aimDirection; }
        }

        //Getter for the _connectionPoint variable.
        public Vector2 ConnectionPoint
        {
            get { return _connectionPoint; }
        }

        public GameObject ConnectedObject
        {
            get { return _connectedObject; }
        }

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _movementHandler = GetComponent<MovementHandler>();
            _attackHandler = GetComponent<AttackHandler>();

            _attackHandler.enabled = false;
        }

        private void Update()
        {
            CalculateAimDirection();

            EnableAttacking();
        }

        private void EnableAttacking()
        {
            if (_inputReader.InputData.AttackPressed)
            {
                _attackHandler.enabled = true;
                _movementHandler.enabled = false;
                _stationaryTentacles.ExtendTentacles();
            }
            

            if(!_inputReader.InputData.AttackHold)
            {
                _attackHandler.enabled = false;
                _movementHandler.enabled = true;
                _stationaryTentacles.RetractTentacles();
            }
        }

        /*
         * This function calculates the unit vector from the players current position to the current mouse position.
         * It stores the unit vectore in the _aimDirection variable.
         */
        private void CalculateAimDirection()
        {
            _aimDirection = (_inputReader.InputData.Aim - (Vector2)transform.position).normalized;
        }

        
        /*
         * This function checks if the player is aiming at a valid object.
         * The layer of valid objects will change depending on whether the player is attacking mode or movement mode.
         * It checks by performing a raycast for objects on a particular layer.
         * If it hits an object it stores its position in _connectionPoint and returns true.
         */
        public bool AimingAtValidSurface(LayerMask layer)
        {
            RaycastHit2D[] hit = new RaycastHit2D[1];
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(layer);

            if (Physics2D.Raycast(transform.position, _aimDirection, filter, hit, _maxReach) > 0)
            {
                _connectionPoint = hit[0].point;
                _connectedObject = hit[0].transform.gameObject;
                return true;
            }
            return false;
        }

        /*
         * This method draws the tentacle from the a start point towards some end point.
         * The line will only be drawn if some active condition is true.
         */
        public void DrawLine(Vector2 startPoint, Vector2 endPoint, bool activeCondition)
        {
            if (activeCondition)
            {
                _lineRenderer.enabled = true;

                Vector3[] positions = new Vector3[] { startPoint, endPoint };
                _lineRenderer.SetPositions(positions);
            }
            else
            {
                _lineRenderer.enabled = false;
            }
        }
    }
}