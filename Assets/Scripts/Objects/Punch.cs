using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Punch : MonoBehaviour
{
    [SerializeField] private Transform _endPoint;
    [SerializeField] private float _punchTime;
    [SerializeField] private float _retractionTime;

    private Rigidbody2D _rb;
    private float _punchSpeed;
    private float _retractionSpeed;

    private bool _punching;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _punchSpeed = Vector2.Distance(transform.position, _endPoint.position)/_punchTime;
        _retractionSpeed = Vector2.Distance(transform.position, _endPoint.position) / _retractionTime;
        _punching = true;
    }

    private void Update()
    {
        if (_punching)
        {
            _rb.velocity = _punchSpeed * transform.right;
        }
        else
        {
            _rb.velocity = -_retractionSpeed * transform.right;
        }
    }
}
