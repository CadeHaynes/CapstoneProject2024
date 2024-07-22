using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BreakOnContact : MonoBehaviour
{
    private Explodable exploder;
    [SerializeField] private LayerMask breakingLayers;
    [SerializeField] private float minimumBreakVelocity;

    private void Start()
    {
        exploder = GetComponent<Explodable>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= minimumBreakVelocity)
        {
            if ((breakingLayers & (1 << collision.gameObject.layer)) != 0)
            {
                exploder.explode();
            }
        }
    }
}
