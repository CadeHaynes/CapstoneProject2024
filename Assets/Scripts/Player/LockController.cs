using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

namespace Player
{
    public class LockController : MonoBehaviour
    {
        /*
         * This class handles the player's ability to lock in place
         * It determines the targert positions for each of the stabilising tentacles
         */

        /*
         * _statManager is a reference to the StatManager script
         * _stabilisers holds all of the tentacles being used to draw the locking tentacles
         */
        [SerializeField] private StatManager _statManager;
        [SerializeField] private TentacleDrawer[] _stabilisers;

        /*
         * _inputReader is a reference to the inputReader script
         * _playerState is a reference to the playerState script
         */
        private InputReader _inputReader;
        private PlayerState _playerState;

        /*
         * _springJoint is used to create an elastic effect
         */
        private SpringJoint2D _springJoint;

        /*
         * _stabiliserConnectionPoints is used to store where each of the tentacles needs to grab
         * _stabilised is a boolean that tells the script whether or not we have fired all of the tentacles
         */
        private List<Vector2> _stabiliserConnectionPoints;
        private bool _stabilised;

        //Fmod sounds
        [SerializeField] private EventReference _tentGrabSound, _tentShootSound;


        private void Awake()
        {
            _playerState = GetComponent<PlayerState>();
            _springJoint = GetComponent<SpringJoint2D>();
            _stabiliserConnectionPoints = new List<Vector2>();
        }

        private void Start()
        {
            _inputReader = InputReader.Instance;

            if (_inputReader == null)
            {
                Debug.LogError("There is not inputReader in the scene");
            }
        }

        private void Update()
        {
            if (_inputReader.LockPressed)
            {
                ToggleJoint(true);
                FindStabiliserConnections();
            }

            if (!_inputReader.LockPressed && !_inputReader.LockHeld)
            {
                ToggleJoint(false);
                _stabilised = false;
            }

            if (_springJoint.enabled && _springJoint.frequency < _statManager.MaximumFrequency)
            {
                UpdateSpringJointFrequency();
            }

            if (_playerState.Locked)
            {
                FireStabilisers();
            }
        }

        /*
         * Enables and disables the spring joint and tentacle drawers
         */
        private void ToggleJoint(bool val)
        {
            _springJoint.enabled = val;
            _springJoint.connectedAnchor = transform.position;
            _springJoint.frequency = _statManager.MinimumFrequency;

            foreach (TentacleDrawer tent in _stabilisers)
            {
                tent.ToggleRenderer(val);
            }

            _playerState.Locked = val;
        }

        /*
         * Increases the spring joint frequency from the minimum to the maximum
         * A high frequency means more stiff
         * Creates the non rigid effect
         */
        private void UpdateSpringJointFrequency()
        {
            _springJoint.frequency += Time.deltaTime * _statManager.FrequencyRateOfChange;

            if (_springJoint.frequency > _statManager.MaximumFrequency)
            {
                _springJoint.frequency = _statManager.MaximumFrequency;
            }
        }

        /*
         * Finds the closest point in even distribution zones
         */
        private void FindStabiliserConnections()
        {
            _stabiliserConnectionPoints.Clear();

            float searchAngle = 360 / _stabilisers.Length;

            float checkAngle = searchAngle / _statManager.ChecksPerSegment;

            for (int i = 0; i < _stabilisers.Length; i++)
            {
                float minDist = float.MaxValue;
                Vector2 closestPoint = Vector2.zero;

                for (int j = 0; j < _statManager.ChecksPerSegment; j++)
                {
                    float angle = searchAngle * i + checkAngle * j;
                    Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

                    RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, _statManager.MaximumSwingReach, _statManager.StabiliserConnectionLayers);

                    if (hit.collider != null)
                    {
                        if (hit.distance < minDist)
                        {
                            minDist = hit.distance;
                            closestPoint = hit.point;
                        }
                    }
                }

                //Play Sound
                AudioManager.instance.PlayOneShot(_tentShootSound, this.transform.position);
                _stabiliserConnectionPoints.Add(closestPoint);
            }
        }

        /*
         * Plays the shooting animation for each of the stabilisers
         */
        private void FireStabilisers()
        {
            int index = 0;

            foreach (TentacleDrawer tent in _stabilisers)
            {
                if (tent.Straighten)
                {
                    tent.DrawHook(transform.position, _stabiliserConnectionPoints[index]);
                }
                else
                {
                    tent.FireTentacle(transform.position, _stabiliserConnectionPoints[index]);
                }
                index++;
                if (!_stabilised)
                {
                    //Play Sound
                    AudioManager.instance.PlayOneShot(_tentGrabSound, this.transform.position);
                }
            }
            _stabilised = true;
        }
    }
}
