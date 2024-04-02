using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrackPlayer : MonoBehaviour
{
    [SerializeField] private Transform[] bodyParts;
    private Rigidbody player;
    private Rigidbody rb;

    private void Awake()
    {
        player = transform.parent.GetComponent<Rigidbody>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        rb.velocity = player.velocity;
        ResetBodyPartPositions();
    }

    private void ResetBodyPartPositions()
    {
        Vector3 offset;

        offset = transform.localPosition;

        transform.localPosition = Vector3.zero; transform.localRotation = Quaternion.identity;

        for (int i = 0; i < bodyParts.Length; i++)
        {
            bodyParts[i].localPosition -= offset;
        }
    }
}
