using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Android;

namespace Player
{
    public class HookDrawer : MonoBehaviour
    {
        [SerializeField] private int _resolution;
        [SerializeField] private float _straightenSpeed;

        [SerializeField] private AnimationCurve _hookShape;
        [SerializeField] private float _startingSize;

        [SerializeField] private AnimationCurve _progressionCurve;
        [SerializeField] private float _progressionSpeed;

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

        public bool FireHook(Vector2 startPos, Vector2 endPos)
        {
            for (int i = 0; i < _resolution; i++)
            {
                float delta = (float)i / ((float)_resolution - 1f);
                Vector2 offset = Vector2.Perpendicular(endPos- startPos).normalized * _hookShape.Evaluate(delta) * _startingSize;
                Vector2 targetPosition = Vector2.Lerp(startPos, endPos, delta) + offset;
                Vector2 currentPosition = Vector2.Lerp(startPos, targetPosition, _progressionCurve.Evaluate(_time) * _progressionSpeed);

                _lineRenderer.SetPosition(i, currentPosition);
            }

            return _straighten = _lineRenderer.GetPosition(_resolution - 1).x == endPos.x;
        }

        public void DrawHook(Vector3 startPos, Vector3 endPos)
        {
            if (_straighten && _currentSize > 0)
            {
                _currentSize -= Time.deltaTime * _straightenSpeed;

                for (int i = 0; i < _resolution; i++)
                {
                    float delta = (float)i / ((float)_resolution - 1f);
                    Vector2 offset = Vector2.Perpendicular(endPos - startPos).normalized * _hookShape.Evaluate(delta) * _currentSize;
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

        public void ResetRenderer()
        {
            _lineRenderer.SetPosition(1, transform.position);
            _lineRenderer.positionCount = _resolution;
            _time = 0f;
            _currentSize = _startingSize;
            _straighten = false;
        }

        public void ToggleRenderer(bool val)
        {
            _lineRenderer.enabled = val;
            ResetRenderer();
        }

        public bool Straighten { get { return _straighten; } }
    }
}