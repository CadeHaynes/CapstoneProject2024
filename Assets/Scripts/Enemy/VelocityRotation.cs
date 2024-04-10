using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VelocityRotation : MonoBehaviour
{
    [SerializeField] Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rb.transform.rotation = Quaternion.LookRotation(rb.velocity, Vector3.up);
    }
}
