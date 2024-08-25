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
        /*
         * Returns the value that the camera size should be divided by, based on the time since the zoom effect started.
         * Assumes that we the zoom has started and that it is before the zoom is supposed to finish.
         * 
         * Return value is a quartic function in the form f(x)=-((b-1)/a^4)*(x-a)^4+b
         *   Where:
         *     x = timeOffset
         *     f(x) = Return value. Camera size will be: defaultZoom / f(x)
         *     a = _zoomPeriod / 2, which is the turning point x of the graph
         *     b = _zoomMaxDenominator, which is the turning point y of the graph
         *   The turning point is (a, b)
         *   The graph intersects at (0, 1)
         *   The graph is symmetrical and returns to f(x)=1 at x=_zoomPeriod
         * 
         * The purpose of this function is to increase from 1 to _zoomMaxDenominator, decrease back to 1, over the
         * domain [0,_zoomPeriod]. A quartic function was used over a parabola because it's a sharper increase and
         * decrease.
         */

        float turningPointX = _zoomPeriod / 2.0f;
        float turningPointY = _zoomMaxDenominator;
        float a = -(turningPointY - 1) / Mathf.Pow(turningPointX, 4.0f);
        
        return a * Mathf.Pow(timeOffset - turningPointX, 4.0f) + turningPointY;
    }
}
