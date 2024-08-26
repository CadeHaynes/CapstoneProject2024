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
        private bool _logsEnabled = false;

        public int Injure()
        {
            /*
             * Return
             *   0: Could not injure anything
             *   1: Injured a BodySprite normally but nothing was disconnected
             *   2: Injured a BodySprite and something was disconnected
             */

            for (int attempts = 0; attempts < 30; attempts++)
            {
                int injuryResult = _bodySprites[Random.Range(0, _bodySprites.Length)].Injure();
                switch (injuryResult)
                {
                    case 0:
                        break;
                    case 1:
                        return 1;
                    case 2:
                        return 2;
                    default:
                        Debug.LogError("Unknown return value " + injuryResult + " for BodySprite::Injure() in BodyInjuries!");
                        break;
                }
            }

            if (_logsEnabled) Debug.Log("Failed to injure");
            return 0;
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