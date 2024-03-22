using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    ///Summary
    ///The purpose of this class is to handle the player inputs
    ///This class will create spring joints with variable attributes that should simulate moving via grappling hook
    ///

    #region Inspector Variables
    //Variables to be Instantiated in the Unity Inspector
    [Header ("HOOK STATS")] 
    [SerializeField] private LayerMask HookableLayer;

    [Header("SPRING JOINT STATS")]
    [SerializeField] private float damper;
    [SerializeField] private float spring;

    [Header("RETICLE")]
    [SerializeField] private GameObject reticle;
    #endregion

    #region External References
    //External References
    private Rigidbody rb;
    private InputReader inputReader;
    private ConstantForce force;
    private ReticleMovement reticleMovement;
    #endregion

    private void Awake()
    {
        //Assign Component References
        rb = GetComponent<Rigidbody>();

        inputReader = GetComponent<InputReader>();

        force = GetComponent<ConstantForce>();

        joint = gameObject.GetComponent<SpringJoint>();

        reticleMovement = reticle.GetComponent<ReticleMovement>();
    }

    private void Update()
    {
        CalculateHookTarget();
        HandleHook();

        HandleReticle();
        ApplyForce();
    }

    private Vector2 hookEndPosition;
    private void CalculateHookTarget()
    {
        hookEndPosition = - transform.position;
        hookEndPosition += inputReader.inputs.aim;
        hookEndPosition.Normalize();
    }

    SpringJoint joint;
    private void HandleHook()
    {
        Debug.DrawRay(transform.position, hookEndPosition, Color.green);

        if (inputReader.inputs.shootPressed)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, hookEndPosition, out hit, 100, HookableLayer))
            {
                joint.autoConfigureConnectedAnchor = false;
                joint.connectedAnchor = hit.point;
                joint.spring = spring;
                joint.damper = damper;
                joint.maxDistance = Vector2.Distance(transform.position, hit.point);
            }
        }

        if (!inputReader.inputs.shootHold)
        {
            joint.maxDistance = Mathf.Infinity;
            joint.spring = 0;
            joint.damper = 0;
        }
    }

    private void HandleReticle()
    {
        if (inputReader.inputs.shootPressed)
        {
            reticle.SetActive(true);
            reticle.transform.position = inputReader.inputs.aim;
        }

        if (!inputReader.inputs.shootHold)
        {
            reticle.SetActive(false);
        }
    }

    private void ApplyForce()
    {
        if (inputReader.inputs.shootHold)
        {
            force.force = new Vector3(reticleMovement.force, 0, 0);
        }
        else
        {
            force.force = Vector3.zero;
        }
    }
}
