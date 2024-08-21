using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothingSpeed = 0.125f;
    [SerializeField] private Vector3 offset;
    [SerializeField] private readonly float SIZE = 25.0f;
    private Camera _camera;
    private float _timeStartedZoom = 0.0f;
    private float _zoomPeriod = 0.0f;
    private float _zoomMaxDenominator = 2.0f;

    private Vector3 velocity;

    public void Start()
    {
        _camera = GetComponent<Camera>();
        if (_camera == null)
        {
            Debug.LogError("Could not find Camera component in PlayerCamera!");
            return;
        }
    }

    private void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;

        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothingSpeed);

        transform.position = smoothedPosition;
    }

    public void Update()
    {
        if (Time.time > _timeStartedZoom && Time.time - _timeStartedZoom < _zoomPeriod)
        {
            _camera.orthographicSize = SIZE / _zoomDenominator(Time.time - _timeStartedZoom);
        }
    }

    public void Zoom(float zoomPeriod, float zoomMaxDenominator)
    {
        if (zoomPeriod < 0.0f)
        {
            Debug.LogError("Cannot zoom for less than 0 seconds! Tried to zoom for " + zoomPeriod + " seconds!");
            return;
        }
        if (zoomMaxDenominator < 1.0f)
        {
            Debug.LogError("Zoom max denominator must be at least 1! Tried to zoom with value of " + zoomMaxDenominator + "!");
            return;
        }
        _timeStartedZoom = Time.time;
        
        _zoomPeriod = zoomPeriod;
        _zoomMaxDenominator = zoomMaxDenominator;
    }

    private float _zoomDenominator(float timeOffset)
    {
        float a, b;
        float height = _zoomMaxDenominator - 1.0f;

        a = (-4.0f * height) / (_zoomPeriod * _zoomPeriod);
        b = ( 4.0f * height) / _zoomPeriod;

        return a * timeOffset * timeOffset + b * timeOffset + 1.0f;
    }
}
