using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerUI
{
    public class ObjectReticle : MonoBehaviour
    {
        private enum DisplayState 
        {
            Hidden,
            Aimed,
            Targeted
        }

        [SerializeField] private float _radiusToPlayerMin;
        [SerializeField] private float _radiusToPlayerRatio;
        [SerializeField] private float _radiusToPlayerMax;
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private Sprite _aimedSprite;
        [SerializeField] private Sprite _targetedSprite;
        [SerializeField] private Material _aimedLineMaterial;
        [SerializeField] private Material _targetedLineMaterial;

        private SpriteRenderer _sprite;
        private LineRenderer _lineRenderer;
        private DisplayState _displayState = DisplayState.Hidden;
        
        public void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            if (_sprite == null)
            {
                Debug.LogError("Could not find SpriteRenderer in ObjectReticle!");
                return;
            }

            _lineRenderer = GetComponent<LineRenderer>();
            if (_lineRenderer == null)
            {
                Debug.LogError("Could not find LineRenderer in ObjectReticle!");
                return;
            }

            if (_aimedSprite == null)
            {
                Debug.LogError("Missing _aimedSprite in ObjectReticle!");
                return;
            }

            if (_targetedSprite == null)
            {
                Debug.LogError("Missing _targetedSprite in ObjectReticle!");
                return;
            }

            if (_aimedLineMaterial == null)
            {
                Debug.LogError("Missing _aimedLineMaterial in ObjectReticle!");
                return;
            }

            if (_targetedLineMaterial == null)
            {
                Debug.LogError("Missing _targetedLineMaterial in ObjectReticle!");
                return;
            }
        }

        private void _setDisplayState(DisplayState state)
        {
            _displayState = state;
            switch (_displayState)
            {
                case DisplayState.Hidden:
                    _sprite.sprite = _aimedSprite;
                    _sprite.enabled = false;
                    _lineRenderer.positionCount = 0;
                    break;
                case DisplayState.Aimed:
                    _sprite.sprite = _aimedSprite;
                    _sprite.enabled = true;
                    _lineRenderer.material = _aimedLineMaterial;
                    break;
                case DisplayState.Targeted:
                    _sprite.sprite = _targetedSprite;
                    _sprite.enabled = true;
                    _lineRenderer.material = _targetedLineMaterial;
                    break;
            }
        }

        public void SetAppearance(Vector2 direction, bool targeted, float distance)
        {
            if (direction.x == 0.0f && direction.y == 0.0f)
            {
                _setDisplayState(DisplayState.Hidden);
                return;
            }

            direction.Normalize();

            float radius = _radiusToPlayerMax;
            if (targeted)
            {
                radius = _radiusToPlayerRatio * distance;
                if (radius < _radiusToPlayerMin) radius = _radiusToPlayerMin;
                if (radius > _radiusToPlayerMax) radius = _radiusToPlayerMax;
            }
            
            float x = radius * direction.x;
            float y = radius * direction.y;
            Vector3 pos = new Vector3(x, y, 0.0f);

            transform.position = pos + _playerTransform.position;
            transform.rotation = Quaternion.identity;

            Vector3[] linePoints = new Vector3[2];
            linePoints[0] = _playerTransform.position;
            linePoints[1] = transform.position;
            _lineRenderer.positionCount = 2;
            _lineRenderer.SetPositions(linePoints);

            if (targeted)
                _setDisplayState(DisplayState.Targeted);
            else
                _setDisplayState(DisplayState.Aimed);
        }
    }
}