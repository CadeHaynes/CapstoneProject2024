using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Giantist
{
    public class GiantistMovement : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed;

        private Rigidbody2D _rb;

        private void Start ()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update ()
        {
            _rb.velocity = Vector3.right * _moveSpeed;
        }
    }
}
