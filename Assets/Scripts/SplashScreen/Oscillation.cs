using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Oscillation : MonoBehaviour
{
    private float _time;
    private float _offset;

    [SerializeField] private float _angle;
    [SerializeField] private float _speed;
    [SerializeField] private Rigidbody2D _rigidbody;

    private void Start()
    {
        _offset = transform.rotation.eulerAngles.z;
    }

    private void Update()
    {
        _time += Time.deltaTime * _speed;
        float scaler = Mathf.Cos(_time);
        _rigidbody.rotation = _offset + _angle * scaler;
    }
}
