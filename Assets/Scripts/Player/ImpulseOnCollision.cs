using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImpulseOnCollision : MonoBehaviour
{
    [SerializeField] private float power;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

        if ( rb != null)
        {
            rb.AddForce(_rb.velocity * power);
        }
    }
}
