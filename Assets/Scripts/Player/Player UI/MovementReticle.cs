using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerUI
{
    public class MovementReticle : MonoBehaviour
    {
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private GameObject _particles;
        [SerializeField] private float _surfaceEndpointOffset;
        [SerializeField] private float _lineFadeStart;
        [SerializeField] private float _lineFadeEnd;
        [SerializeField] private float _lineRefade;
        [SerializeField] private float _lineMinAlpha;
        [SerializeField] private float _lineMaxAlpha;

        private SpriteRenderer _sprite;
        private LineRenderer _lineRenderer;
        
        public void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            if (_sprite == null)
            {
                Debug.LogError("Could not find SpriteRenderer in ObjectReticle!");
                return;
            }

            if (_particles == null)
            {
                Debug.LogError("Could not find particle child in ObjectReticle!");
                return;
            }

            _lineRenderer = GetComponent<LineRenderer>();
            if (_lineRenderer == null)
            {
                Debug.LogError("Could not find LineRenderer in ObjectReticle!");
                return;
            }
        }

        public void SetPoint(Vector2 point, Vector2 normal, bool visible)
        {
            if (!visible)
            {
                _sprite.enabled = false;
                _particles.SetActive(false);
                _lineRenderer.enabled = false;
                return;
            }

            // Oscillates the sprite position with time
            float oscillationDistance = Mathf.Sin(Time.time * 5.0f) * 0.05f + 0.05f;
            Vector2 oscillation = oscillationDistance * normal;
            point += oscillation;

            // Sets the sprite position
            _sprite.enabled = true;
            transform.position = point;

            // Sets the particle effect position to ignore the sprite position
            _particles.SetActive(true);
            _particles.transform.position = point - oscillation;

            // Sets the sprite rotation based on the normal
            float angle = Mathf.Atan2(normal.y, normal.x);
            transform.rotation = Quaternion.Euler(0.0f, 0.0f, Mathf.Rad2Deg * angle);

            // Sets the line renderer point positions
            _lineRenderer.enabled = true;
            
            Vector3 offset = _surfaceEndpointOffset * normal;
            Vector3 a = _playerTransform.position;
            Vector3 b = transform.position + offset;

            Vector2 line = b - a;
            float lineLength = line.magnitude;
            float fadeStartTime = Mathf.Min(_lineFadeStart / lineLength, 1.0f);
            float fadeEndTime = Mathf.Min(_lineFadeEnd / lineLength, 1.0f);
            float refadeTime = Mathf.Max(1.0f - _lineRefade / lineLength, fadeEndTime);
            
            Vector3[] linePoints = new Vector3[5];
            linePoints[0] = a;
            linePoints[1] = Vector3.Lerp(a, b, fadeStartTime);
            linePoints[2] = Vector3.Lerp(a, b, fadeEndTime);
            linePoints[3] = Vector3.Lerp(a, b, refadeTime);
            linePoints[4] = b;
            
            _lineRenderer.positionCount = 5;
            _lineRenderer.SetPositions(linePoints);

            // Sets the line renderer alpha gradient
            GradientAlphaKey[] keys;
            keys = new GradientAlphaKey[5];
            keys[0] = new GradientAlphaKey(_lineMaxAlpha, 0.0f);
            keys[1] = new GradientAlphaKey(_lineMaxAlpha, fadeStartTime);
            keys[2] = new GradientAlphaKey(_lineMinAlpha, fadeEndTime);
            keys[3] = new GradientAlphaKey(_lineMinAlpha, refadeTime);
            keys[4] = new GradientAlphaKey(_lineMaxAlpha, 1.0f);

            Gradient gradient = new Gradient();
            gradient.alphaKeys = keys;
            _lineRenderer.colorGradient = gradient;
        }
    }
}