using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField] private CombatRoom _combatRoomLock;

    private void OnTriggerEnter2D(Collider2D other)
    {
        _combatRoomLock.OnTriggerEnter2D(other);
        Destroy(gameObject);
    }
}
