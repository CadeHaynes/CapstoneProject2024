using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BodyInjuries
{
    public class BodySprite : MonoBehaviour
    {
        [SerializeField] private Sprite[] _sprites;
        [SerializeField] private BodySprite[] _connectedSprites;
        [SerializeField] private GameObject _bodyPartParent;
        private SpriteRenderer _spriteRenderer;

        private int _injuryLevel = 0;
        private int MAX_INJURY_LEVEL;

        private void DisconnectConnectedSprites()
        {
            foreach (BodySprite part in _connectedSprites)
            {
                part.Disconnect();
                part.gameObject.AddComponent<ConstantForce2D>();
            }
        }

        private void InjureAtMaximum()
        {
            _injuryLevel = -1;
            UpdateSprite();
            
            foreach (BodySprite part in _connectedSprites)
            {
                part.InjureAtMaximum();
            }
        }

        private void UpdateSprite()
        {
            // If the injury level has been incremented beyond the limit, we should disconnect connected sprites
            if (_injuryLevel >= MAX_INJURY_LEVEL)
            {
                _injuryLevel = MAX_INJURY_LEVEL;
                DisconnectConnectedSprites();
                //return;
            }
            
            // If at -1, it means that this part has been disconnected and should display the maximum injury level
            if (_injuryLevel < 0)
            {
                Debug.Log(name + "_sprites.Length: " + _sprites.Length);
                _spriteRenderer.sprite = _sprites[MAX_INJURY_LEVEL];
                return;
            }
            
            _spriteRenderer.sprite = _sprites[_injuryLevel];
        }

        public void Start()
        {
            MAX_INJURY_LEVEL = _sprites.Length - 1;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            UpdateSprite();
        }
        
        public bool Injure()
        {
            if (_injuryLevel >= 0 && _injuryLevel < MAX_INJURY_LEVEL)
            {
                _injuryLevel++;
                UpdateSprite();
                return true;
            }

            return false;
        }

        public void Disconnect()
        {
            if (_bodyPartParent != null)
            {
                // Disable hinge joint
                HingeJoint2D hinge = _bodyPartParent.GetComponent<HingeJoint2D>();
                if (hinge == null)
                {
                    Debug.LogError("Could not find HingeJoint2D in body part parent while trying to disconnect body part!");
                    return;
                }
                hinge.enabled = false;

                // Move out of player hierarchy
                _bodyPartParent.transform.SetParent(null);

                // Make interactable
                _bodyPartParent.layer = LayerMask.NameToLayer("Interactable");

                // Change to maximum injury level
                InjureAtMaximum();

                // Add velocity
                Rigidbody2D rbParent = _bodyPartParent.GetComponent<Rigidbody2D>();
                if (rbParent == null)
                {
                    Debug.LogError("Rigidbody2D missing in _bodyPartParent while trying to disconnect body part!");
                }
                rbParent.velocity = new Vector2(0.0f, 50.0f);
            }
        }
    }
}