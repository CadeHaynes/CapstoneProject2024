using Enemy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RagdollMass : MonoBehaviour
{
    private Rigidbody2D[] _bodyParts;

    private float _mass;

    private void Start()
    {
        CalculateMass();
    }

    public float CalculateMass()
    {
        _bodyParts = GetComponentsInChildren<Rigidbody2D>();

        _mass = 0;
        foreach (var part in _bodyParts)
        {
            if (part.GetComponent<GunFire>() != null)
            {
                continue;
            }
            _mass += part.mass * part.gravityScale;
        }

        return _mass;
    }
}
