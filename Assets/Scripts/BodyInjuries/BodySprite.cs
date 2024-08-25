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

        public bool Disconnected = false;
        private int _injuryLevel = 0;
        private int MAX_INJURY_LEVEL;
        private bool _logsEnabled = false;

        private bool DisconnectConnectedSprites()
        {
            // Returns true if something was disconnected. False otherwise.
            bool anySpritesWereDisconnected = false;
            
            foreach (BodySprite part in _connectedSprites)
            {
                if (part.Disconnected == false)
                {
                    if (part.Disconnect())
                    {
                        //part.gameObject.AddComponent<ConstantForce2D>();
                        anySpritesWereDisconnected = true;
                    }
                }
            }

            return anySpritesWereDisconnected;
        }

        public void Start()
        {
            MAX_INJURY_LEVEL = _sprites.Length - 1;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer == null)
                Debug.LogError("Could not find SpriteRenderer in BodySprite: " + gameObject.name + "!");

            // Set sprite to _injuryLevel
            if (_injuryLevel < 0 || _injuryLevel > MAX_INJURY_LEVEL)
            {
                Debug.LogError("Injury level for BodySprite " + gameObject.name + " was at invalid injury level: " + _injuryLevel + "!");
                return;
            }
            _spriteRenderer.sprite = _sprites[_injuryLevel];
        }
        
        public int Injure()
        {

            /*
             * Return
             *   0: Could not injure, nothing has changed
             *   1: Injured normally; the only change was that the sprite changed
             *   2: Was already injured to maximum level and now at least one connected sprite was disconnected
             * 
             * Injury level
             *   0: uninjured, default state
             *   1: first damage
             *   2: second damage
             *   ...
             *   MAX_INJURY_LEVEL: most damaged possible
             *   MAX_INJURY_LEVEL + 1: most damaged possible, and any connected sprites are disconnected
             */

            // Injuries are invalid if disconnected
            if (Disconnected)
                return 0;

            // Injure this sprite one level further
            _injuryLevel++;

            // Was already at max and there was nothing to disconnect
            if (_injuryLevel > MAX_INJURY_LEVEL + 1)
            {
                if (_logsEnabled) Debug.Log("BodySprite " + gameObject.name + " could not be injured because it is at max.");
                _injuryLevel = MAX_INJURY_LEVEL + 1;
                return 0;
            }
            
            // Was at max level when this injury was called. Attempt to disconnect sprites.
            if (_injuryLevel > MAX_INJURY_LEVEL)
            {
                if (DisconnectConnectedSprites())
                {
                    // At least one sprite was disconected.
                    if (_logsEnabled) Debug.Log("BodySprite " + gameObject.name + " was at max injury level, and has now disconnected one or more sprites.");
                    return 2;
                }
                // No sprites were disconnected.
                if (_logsEnabled) Debug.Log("BodySprite " + gameObject.name + " could not be injured because it is at max.");
                return 0;
            }

            // Now at or below max injury level. We need to update the sprite
            _spriteRenderer.sprite = _sprites[_injuryLevel];
            if (_logsEnabled) Debug.Log("BodySprite " + gameObject.name + " was injured from " + (_injuryLevel - 1) + " to " + _injuryLevel + ".");
            return 1;
        }

        public bool Disconnect()
        {
            // Note: _bodyPartParent is the physics object that this sprite is a part of.
            
            if (_bodyPartParent == null)
            {
                // This BodySprite cannot be disconnected.
                return false;
            }

            if (_logsEnabled) Debug.Log("BodySprite " + gameObject.name + " is disconnecting.");
            
            // Disable hinge joint
            HingeJoint2D hinge = _bodyPartParent.GetComponent<HingeJoint2D>();
            if (hinge == null)
            {
                Debug.LogError("Could not find HingeJoint2D in body part parent while trying to disconnect body part!");
                return false;
            }
            hinge.enabled = false;

            // Move out of player hierarchy
            _bodyPartParent.transform.SetParent(null);

            // Make interactable
            _bodyPartParent.layer = LayerMask.NameToLayer("Interactable");

            // Mark as disconnected
            Disconnected = true;

            // Change to maximum injury level
            //InjureAtMaximum();

            // Add velocity
            Rigidbody2D rbParent = _bodyPartParent.GetComponent<Rigidbody2D>();
            if (rbParent == null)
            {
                Debug.LogError("Rigidbody2D missing in _bodyPartParent while trying to disconnect body part!");
                return false;
            }
            rbParent.velocity = new Vector2(0.0f, 50.0f);

            return true;
        }
    }
}