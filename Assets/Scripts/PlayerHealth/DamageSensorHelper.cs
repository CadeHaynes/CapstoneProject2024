using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerHealth
{
    public class DamageSensorHelper : MonoBehaviour
    {
        [SerializeField] private PlayerDamageSensor _damageSensor;
        private LayerMask _collidableLayers;

        public void Start()
        {
            if (_damageSensor == null)
            {
                Debug.LogError("DamageSensor missing in DamageSensorHelper " + gameObject.name + "!");
                return;
            }

            _collidableLayers = LayerMask.GetMask("Hazard", "Hookable");
        }

        private bool _collidable(int layer)
        {
            int layerBinary = 1 << layer;
            return (layerBinary & _collidableLayers) > 0;
        }

        private Hazard _getHazard(Collider2D collider)
        {
            Hazard hazard = collider.transform.GetComponent<Hazard>();
            
            if (hazard == null)
            {
                Debug.LogError("Collided with object " + collider.gameObject.name + " in hazard or hookable layer, but the collider does not contain the Hazard script!");
                return null;
            }

            return hazard;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (_collidable(collision.gameObject.layer))
            {
                Hazard hazard = _getHazard(collision.collider);
                _damageSensor.HazardCollisionEnter(hazard, collision.collider, collision.relativeVelocity);
            }
        }

        public void OnCollisionStay2D(Collision2D collision)
        {
            if (_collidable(collision.gameObject.layer))
            {
                Hazard hazard = _getHazard(collision.collider);
                _damageSensor.HazardCollisionStay(hazard);
            }
        }

        public void OnCollisionExit2D(Collision2D collision)
        {
            if (_collidable(collision.gameObject.layer))
            {
                Hazard hazard = _getHazard(collision.collider);
                _damageSensor.HazardCollisionExit(hazard);
            }
        }
    }
}