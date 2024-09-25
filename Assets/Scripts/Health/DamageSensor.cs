using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Health
{
    public class DamageSensor : MonoBehaviour
    {
        [SerializeField] private DamageAggregator _damageAggregator;
        [SerializeField] private LayerMask _collidableLayers;

        public void Start()
        {
            if (_damageAggregator == null)
            {
                Debug.LogError("DamageAggregator missing in DamageSensor " + gameObject.name + "!");
                return;
            }
        }

        private bool _collidable(int layer)
        {
            int layerBinary = 1 << layer;
            return (layerBinary & _collidableLayers) > 0;
        }

        private Hazard _getHazard(Collider2D collider)
        {
            return collider.transform.GetComponent<Hazard>();
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (_collidable(collision.gameObject.layer))
            {
                Hazard hazard = _getHazard(collision.collider);
                _damageAggregator.HazardCollisionEnter(hazard, collision.collider, collision.relativeVelocity);
            }
        }

        public void OnTriggerEnter2D(Collider2D collider)
        {
            if (_collidable(collider.gameObject.layer))
            {
                Hazard hazard = _getHazard(collider);
                Rigidbody2D rigidbody = _damageAggregator.Rigidbody;
                if (rigidbody == null)
                {
                    Debug.LogError("Could not find Rigidbody2D in DamageAggregator during OnTriggerEnter2D!");
                    return;
                }
                _damageAggregator.HazardCollisionEnter(hazard, collider, rigidbody.velocity);
            }
        }

        public void OnCollisionStay2D(Collision2D collision)
        {
            if (_collidable(collision.gameObject.layer))
            {
                Hazard hazard = _getHazard(collision.collider);
                _damageAggregator.HazardCollisionStay(hazard);
            }
        }

        public void OnTriggerStay2D(Collider2D collider)
        {
            if (_collidable(collider.gameObject.layer))
            {
                Hazard hazard = _getHazard(collider);
                _damageAggregator.HazardCollisionStay(hazard);
            }
        }

        public void OnCollisionExit2D(Collision2D collision)
        {
            if (_collidable(collision.gameObject.layer))
            {
                Hazard hazard = _getHazard(collision.collider);
                _damageAggregator.HazardCollisionExit(hazard);
            }
        }

        public void OnTriggerExit2D(Collider2D collider)
        {
            if (_collidable(collider.gameObject.layer))
            {
                Hazard hazard = _getHazard(collider);
                _damageAggregator.HazardCollisionExit(hazard);
            }
        }
    }
}