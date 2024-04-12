//using PlayerMovement;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ReticleController : MonoBehaviour
//{
//    [SerializeField] private float _speed;
//    [SerializeField] private InputReader _inputReader;

//    private Rigidbody _rb;

//    private Vector2 _direction;

//    private void Awake()
//    {
//        _rb = GetComponent<Rigidbody>();
//    }

//    private void Update()
//    {
//        GetDirection();
//        _rb.velocity = _speed * _direction;
//    }

//    private void GetDirection()
//    {
//        _direction = _inputReader.InputData.Aim - transform.position;
//    }
//}
