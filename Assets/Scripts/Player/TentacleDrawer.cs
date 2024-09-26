using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class TentacleDrawer : MonoBehaviour
    {
        /*
         * This class is designed to handle the animation and feedback from the tentacle
         * It notifies callers if the tentacle has reached the connection point
         * It plays an animation
         * It updates the tentacle to the correct position
         */

        /*
         * _resolution is used to determine how many points along the path are required
         * _straightenSpeed is used to speed up how quickly the tentacle changes from curved to straight
         * _shape is the starting shape of the tentacle
         * _startingSize is the starting size of the wave
         * _progressionCurve is used to change the rate of straightening
         * _progressionSpeed is used to change the rate of progression
         */
        [SerializeField] private int _resolution;
        [SerializeField] private float _straightenSpeed;

        [SerializeField] private AnimationCurve _shape;
        [SerializeField] private float _startingSize;

        [SerializeField] private AnimationCurve _progressionCurve;
        [SerializeField] private float _progressionSpeed;

        /*
         * _lineRenderer is a reference to the line renderer component;
         * _straighten is a boolean to tell the tentacle to striaghten out the line
         * _time is a record of the current time
         * _currentSize determines how large the tentacle currently is
         */
        private LineRenderer _lineRenderer;

        private bool _straighten;

        private float _time;
        private float _currentSize;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }

        private void Update()
        {
            _time += Time.deltaTime;
        }

        /*
         * Called when you want to shoot the tentacle
         * returns true when the tentacle has reached the end position
         */
        public bool FireTentacle(Vector2 startPos, Vector2 endPos)
        {
            for (int i = 0; i < _resolution; i++)
            {
                float delta = (float)i / ((float)_resolution - 1f);
                Vector2 offset = Vector2.Perpendicular(endPos - startPos).normalized * _shape.Evaluate(delta) * _startingSize;
                Vector2 targetPosition = Vector2.Lerp(startPos, endPos, delta) + offset;
                Vector2 currentPosition = Vector2.Lerp(startPos, targetPosition, _progressionCurve.Evaluate(_time) * _progressionSpeed);
                _lineRenderer.SetPosition(i, currentPosition);
            }
            return _straighten = _lineRenderer.GetPosition(_resolution - 1).x == endPos.x;
        }

        /*
         * This method is called to draw the tentacle once it has reached the end point
         * If the size is greater than 0 and straighten is true then we reduce the size to make the line straight
         */
        public void DrawHook(Vector3 startPos, Vector3 endPos)
        {
            if (_straighten && _currentSize > 0)
            {
                _currentSize -= Time.deltaTime * _straightenSpeed;

                for (int i =0; i < _resolution; i++)
                {
                    float delta = (float)i / ((float)_resolution - 1f);
                    Vector2 offset = Vector2.Perpendicular(endPos - startPos).normalized * _shape.Evaluate(delta) * _currentSize;
                    Vector2 targetPosition = Vector2.Lerp(startPos, endPos, delta) + offset;
                    Vector2 currentPosition = Vector2.Lerp(startPos, targetPosition, _progressionCurve.Evaluate(_time) * _progressionSpeed);

                    _lineRenderer.SetPosition(i, currentPosition);
                }
            }
            else
            {
                _lineRenderer.positionCount = 2;
                _lineRenderer.SetPositions(new Vector3[] { startPos, endPos });
            }
        }
        
        /*
         * This method is called when we no longer want to draw the tentacle
         * It resets the values to default enabling the object to be reused
         */
        public void ResetRenderer()
        {
            _lineRenderer.SetPosition(1, transform.position);
            _lineRenderer.positionCount = _resolution;
            _time = 0;
            _currentSize = _startingSize;
            _straighten = false;
        }

        /*
         * Called when we want to change the state of the tentacle
         * val = true turns on the tentacle
         * val = false turns off the tentacle
         */
        public void ToggleRenderer(bool val)
        {
            _lineRenderer.enabled = val;
            ResetRenderer();
        }

        /*
         * Getter for the _straighten attribute
         */
        public bool Straighten { get { return _straighten; } }
    }
}
