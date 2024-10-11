using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Giantist
{
    public class GiantistMovement : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed;
        [SerializeField] private Transform _player;
        [SerializeField] private Collider2D _collider;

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

            if (_player.position.x < _collider.bounds.center.x)
            {
                _player.position = _collider.bounds.center + new Vector3(3.0f, 0.0f, 0.0f);
            }
        }

        public void ReachedEnd()
        {
            _end = true;
        }
    }
}
