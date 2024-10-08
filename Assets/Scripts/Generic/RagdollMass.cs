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
            _mass += part.mass;
        }

        return _mass;
    }
}
