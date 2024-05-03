using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class TemporaryCollisionControl : MonoBehaviour
    {
        [SerializeField] float _offset = 10;
        [SerializeField] int _layerChangeTo;
        Vector3 _targetPos;
        bool _boundChecked = false;
        float timer = 0;

        void Update()
        {
            if (InBounds() && !_boundChecked)
            {
                _boundChecked = true;
                gameObject.layer = _layerChangeTo;
            }

            if (timer < 1)
            {
                timer += Time.deltaTime;
            }
            else if (gameObject.layer != _layerChangeTo)
            {
                gameObject.layer = _layerChangeTo;
            }
        }

        public void SetTarget(Vector3 pos)
        {
            _targetPos = pos;
        }

        bool InBounds()
        {
            if (Vector3.Distance(_targetPos, transform.position) <= _offset)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
