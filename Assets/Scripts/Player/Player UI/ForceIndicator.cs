using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerUI
{
    public class ForceIndicator : MonoBehaviour
    {
        [SerializeField] private float _radiusConstant;
        
        private SpriteRenderer _spriteRenderer;
        private float _radius;
        private Transform _rotatingCentre;

        public Transform RotatingCentre
        {
            set
            {
                _rotatingCentre = value;

                _radius = _radiusConstant;

                Bounds bounds;
                SpriteRenderer spriteRenderer = _rotatingCentre.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    bounds = spriteRenderer.sprite.bounds;
                }
                else
                {
                    MeshRenderer meshRenderer = _rotatingCentre.GetComponent<MeshRenderer>();
                    if (meshRenderer != null)
                    {
                        bounds = meshRenderer.bounds;
                    }
                    else
                    {
                        return;
                    }
                }

                float w = bounds.extents.x;
                float h = bounds.extents.y;

                _radius = Mathf.Sqrt(w * w + h * h) + _radiusConstant;
            }

            get
            {
                return _rotatingCentre;
            }
        }

        public void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer == null)
            {
                Debug.LogError("SpriteRenderer missing in ForceIndicator!");
                return;
            }
        }
        
        public void UpdatePosition(Vector2 direction)
        {
            if (RotatingCentre == null) Destroy(gameObject);

            if (direction == Vector2.zero)
            {
                _spriteRenderer.enabled = false;
                return;
            }
            _spriteRenderer.enabled = true;
            
            if (direction.magnitude > 0.5f)
                direction.Normalize();
            else
                direction = direction * 2.0f;
            
            Vector3 pos = direction * _radius;
            transform.position = RotatingCentre.position + pos;

            transform.rotation = Quaternion.Euler(0.0f, 0.0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }
    }
}