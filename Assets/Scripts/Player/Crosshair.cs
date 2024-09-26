using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class Crosshair : MonoBehaviour
    {
        /*
         * This class will handle the behaviour of the crosshair.
         * The crosshair will be a set distance away from the player
         * The crosshair will be visible while the payer is not connected
         * The crosshair will move with the corresponding aim input
         */

        /*
         * _sprite is used to manage the visibility of the sprite
         */
        private SpriteRenderer _sprite;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
        }

        /*
         * This method is used to set the position of the crosshair
         */
        public void SetPosition(Vector2 origin, Vector2 direction, float offset)
        {
            transform.position = origin + direction.normalized * offset;
        }

        /*
         * This method is used to set the visibility of the crosshair
         */
        public void SetVisibility(bool val)
        {
            _sprite.enabled = val;
        }
    }
}
