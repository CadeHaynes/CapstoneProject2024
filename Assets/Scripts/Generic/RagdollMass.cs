using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RagdollMass : MonoBehaviour
{
    [SerializeField] private List<Rigidbody2D> _bodyParts;

    private float _mass;

    private void Start()
    {
        _mass = 0.0f;
        CalculateMass();
    }

    private void CalculateMass()
    {
        foreach (var part in _bodyParts)
        {
            _mass += part.mass;
        }
    }

    public float Mass { get { return _mass; } }
}
