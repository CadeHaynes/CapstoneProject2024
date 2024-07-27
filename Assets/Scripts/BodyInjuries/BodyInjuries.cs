using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace BodyInjuries
{
    public class BodyInjuries : MonoBehaviour
    {
        [SerializeField] private BodySprite[] _bodySprites;
        [SerializeField] private bool _injureButton = false;
        private bool _injureOnNextUpdate = false;

        public void Injure()
        {
            for (int attempts = 0; attempts < 10; attempts++)
            {
                if (_bodySprites[Random.Range(0, _bodySprites.Length)].Injure())
                    break;
            }
        }

        public void OnValidate()
        {
            if (_injureButton)
            {
                _injureButton = false;
                _injureOnNextUpdate = true;
            }
        }

        public void FixedUpdate()
        {
            if (_injureOnNextUpdate)
            {
                _injureOnNextUpdate = false;
                Injure();
            }
        }
    }
}