using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LimbFlailer : MonoBehaviour
{
    private ConstantForce2D _constantForce;
    private float _time;
    [SerializeField] private float _minForce;
    [SerializeField] private float _maxForce;

    void Start()
    {
        _constantForce = GetComponent<ConstantForce2D>();
        Random.InitState(gameObject.GetInstanceID()); 
    }

    void FixedUpdate()
    {
        _time += Time.deltaTime;

        if (_time > 1)
        {
            _constantForce.force = new Vector2(GetRandomForce(), 0);
            _time = 0;
        }
    }

    private float GetRandomForce()
    {
        return Random.Range(_minForce, _maxForce);
    }
}
