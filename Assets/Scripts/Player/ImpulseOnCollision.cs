using NUnit.Framework.Constraints;
using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Giantist
{
    public class ImpulseOnCollision : MonoBehaviour
    {
        [SerializeField] private float power;
        [SerializeField] private Rigidbody2D _rb;
        [SerializeField] private int _ignoreLayer;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            float colliderMass = 0;

            if (collision.transform.tag == "Player" || collision.transform.tag == "Enemy")
            {
                colliderMass = 14;
            }
            else if (rb != null)
            {
                colliderMass = rb.mass;
            }
            else
            {
                return;
            }

            if (collision.transform.tag == "Player")
            {
                LockController lockController = collision.gameObject.GetComponent<LockController>();
                if (lockController != null) lockController.ToggleJoint(false);
                GrabController grabController = collision.gameObject.GetComponent<GrabController>();
                if (grabController != null) grabController.DeactivateHook();
                SwingController swingController = collision.gameObject.GetComponent<SwingController>();
                if (swingController != null) swingController.DeactivateDistanceJoint();
            }

            Vector2 dir = new Vector2(1, Mathf.Clamp((collision.otherCollider.bounds.center.y - collision.transform.position.y), -1, 1));

            if (rb != null)
            {
                rb.AddForce(dir * power * colliderMass, ForceMode2D.Impulse);
            }

            if (collision.gameObject.tag != "Player")
            {
                collision.gameObject.layer = _ignoreLayer;
            }
        }
    }
}
