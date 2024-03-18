using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReticleMovement : MonoBehaviour
{
    [SerializeField] private float maxMoveSpeed;
    [SerializeField] private float slingshotChaseSpeed;
    [SerializeField] private float maxPower;
    [SerializeField] private float maxDistance;
    [SerializeField] private float maxLaunchSpeed;
    [SerializeField] private ConstantForce playerForce;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform pointer;

    #region External References
    //External References
    private Rigidbody rb;
    #endregion

    private float power;

    public float force;

    public Vector2 launch;

    private void Awake()
    {
        //Assign Component References
        rb = GetComponent<Rigidbody>();

    }

    private void OnDisable()
    {
        playerForce.gameObject.GetComponent<Rigidbody>().AddForce(launch, ForceMode.Impulse);
    }

    private void Update()
    {
        GetDirection();

        CalculatePower();

        CalculateLaunch();

        rb.velocity = maxMoveSpeed * direction;
    }

    public Vector2 direction;

    private void GetDirection()
    {
        direction = -pointer.transform.position;
        direction += inputReader.inputs.aim;
        direction.Normalize();
    }

    private void CalculatePower()
    {
        power = Vector2.Distance(pointer.transform.position, inputReader.inputs.aim)/maxDistance;
        power = Mathf.Clamp(power, 0, 1);
        force = -maxPower * power * Mathf.Sign(direction.x);
    }

    private void CalculateLaunch()
    {
        power = Vector2.Distance(pointer.transform.position, inputReader.inputs.aim) / maxDistance;
        power = Mathf.Clamp(power, 0, 1);
        launch = -maxLaunchSpeed * power * direction;
    }
}
