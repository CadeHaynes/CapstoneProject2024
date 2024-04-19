//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;


//namespace PlayerMovement
//{
//    public class RagdollFollower : MonoBehaviour
//    {
//        [SerializeField] private Transform[] _bodyParts;
//        [SerializeField] private Rigidbody _player;
//        private Rigidbody _rb;

//        private void Awake()
//        {
//            _rb = GetComponent<Rigidbody>();
//        }

//        private void Update()
//        {
//            _rb.velocity = _player.velocity;
//            ResetBodyPartPositions();
//        }

//        private void ResetBodyPartPositions()
//        {
//            Vector3 offset;

//            offset = transform.localPosition;

//            transform.localPosition = Vector3.zero; transform.localRotation = Quaternion.identity;

//            for (int i = 0; i < _bodyParts.Length; i++)
//            {
//                _bodyParts[i].localPosition -= offset;
//            }
//        }
//    }
//}