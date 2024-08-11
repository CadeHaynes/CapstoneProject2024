using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

namespace Player
{
    public class HookDrawer : MonoBehaviour
    {
        [SerializeField] private float _incrementRate;

        private LineRenderer _lineRenderer;

        private Vector2 _currentPos;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }

        public bool FireHook(Vector2 endPos)
        {
            _currentPos = _lineRenderer.GetPosition(1);

            Vector2 dir = (endPos - _currentPos).normalized;

            _currentPos += dir * _incrementRate * Time.deltaTime;

            if (dir != (endPos - _currentPos).normalized)
            {
                _currentPos = endPos;
            }

            _lineRenderer.SetPositions(new Vector3[] { transform.position, _currentPos });

            return _currentPos == endPos;
        }

        public void DrawHook(Vector3 startPos, Vector3 endPos)
        {
            _lineRenderer.SetPositions(new Vector3[] { startPos, endPos });
        }

        public void ResetRenderer()
        {
            _lineRenderer.SetPosition(1, transform.position);
        }

        public void ToggleRenderer(bool val)
        {
            _lineRenderer.enabled = val;
            ResetRenderer();
        }
    }
}