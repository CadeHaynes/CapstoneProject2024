using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private Transform _contents;
    [SerializeField] private Transform _player;

    [SerializeField] private float _distanceThreshold;

    private void Update()
    {
        if (DistanceFromPlayer() > _distanceThreshold && _contents.gameObject.activeInHierarchy)
        {
            _contents.gameObject.SetActive(false);
        }
        else if (DistanceFromPlayer() < _distanceThreshold && !_contents.gameObject.activeInHierarchy)
        {
            _contents.gameObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.transform.parent = _contents;
    }

    private float DistanceFromPlayer()
    {
        return Vector2.Distance(transform.position, _player.position);
    }
}
