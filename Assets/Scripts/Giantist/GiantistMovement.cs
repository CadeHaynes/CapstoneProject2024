using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Giantist
{
    public class GiantistMovement : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed;

        private Rigidbody2D _rb;

        private bool _end;

        private void Start ()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update ()
        {
            if (_end)
            {
                _rb.velocity = Vector3.zero;
            }
            else
            {
                _rb.velocity = Vector3.right * _moveSpeed;
            }
        }

        public void ReachedEnd()
        {
            _end = true;
        }
    }
}
