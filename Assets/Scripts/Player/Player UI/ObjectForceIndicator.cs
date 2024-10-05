using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerUI
{
    public class ObjectForceIndicator : ForceIndicator
    {
        public override Transform RotatingCentre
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
    }
}