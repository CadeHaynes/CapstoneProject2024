using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KinematicPositionUpdate : MonoBehaviour
{
    [SerializeField] private Transform target;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rb.MovePosition(target.position);
    }
}
