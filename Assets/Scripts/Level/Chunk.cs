using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private Transform _player;

    [SerializeField] private float _distanceThreshold;
    [SerializeField] private LayerMask _layers;

    private List<GameObject> _disabledObjects = new List<GameObject>();
    private bool _active = true;

    private void Update()
    {
        float distance = DistanceFromPlayer();

        if (distance < _distanceThreshold && !_active)
        {
            EnableObjects();
        }
        else if (distance > _distanceThreshold && _active)
        {
            DisableObjects();
        }
    }

    private void DisableObjects()
    {
         Collider2D[] hit = Physics2D.OverlapBoxAll(transform.position, new Vector2(20, 20), 0, _layers);

        foreach (var obj in hit)
        {
            GameObject target = obj.gameObject;

            if (target != null)
            {
                _disabledObjects.Add(target);
                target.SetActive(false);
            }
        }

        _active = false;
    }

    private void EnableObjects()
    {
        foreach (var obj in _disabledObjects)
        {
            if (obj != null) obj.SetActive(true);
        }

        _disabledObjects.Clear();

        _active = true;
    }

    private float DistanceFromPlayer()
    {
        return Vector2.Distance(transform.position, _player.position);
    }
}
