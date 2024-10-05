using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerUI
{
    public class ForceIndicator : MonoBehaviour
    {
        [SerializeField] protected float _radiusConstant;
        
        protected Transform _rotatingCentre;
        protected float _radius;

        private SpriteRenderer _spriteRenderer;

        public virtual Transform RotatingCentre
        {
            set
            {
                _rotatingCentre = value;
                _radius = _radiusConstant;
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