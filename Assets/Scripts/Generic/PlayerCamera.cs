using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _smoothingSpeed = 0.125f;
    [SerializeField] private Vector3 _offset;
    [SerializeField] private float _distanceThresholdForTransition;
    [SerializeField] private float _camSizeChangeRate;
    [SerializeField] private float SIZE; // 5.0f
    [SerializeField] private float ZOOM_SCALE; // 3.0f
    [SerializeField] private float ZOOM_PERIOD; // 2.5f
    [SerializeField] private float TIME_SLOW_SCALE; // 0.1f
    [SerializeField] private float TIME_SLOW_PERIOD; // 2.5f
    private Camera _camera;
    private float _zoomEndTime = 0.0f;
    private bool _inZoom = false;
    private float _slowmoEndTime = 0.0f;
    private bool _inSlomo = false;

    private float _transitionSpeed;
    private float _currentCamSize;
    private bool _changeTarget;

    private Vector3 velocity;

    private bool _disableSlowmo = false;

    public void Awake()
    {
        _currentCamSize = Camera.main.orthographicSize;
    }

    public void Start()
    {
        _camera = GetComponent<Camera>();
        if (_camera == null)
        {
            Debug.LogError("Could not find Camera component in PlayerCamera!");
            return;
        }

        // Adjusts zoom and time slow periods by the time slow scale
        ZOOM_PERIOD *= TIME_SLOW_SCALE;
        TIME_SLOW_PERIOD *= TIME_SLOW_SCALE;
    }

    private void LateUpdate()
    {
        Vector3 targetPos = _target.position;

        Vector3 targetOffset = _offset;

        Vector3 desiredPosition = targetPos + targetOffset;

        float speed = _changeTarget ? _transitionSpeed : _smoothingSpeed;

        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, speed);

        transform.position = smoothedPosition;

        if (Vector2.Distance(transform.position, desiredPosition) < _distanceThresholdForTransition)
        {
            _changeTarget = false;
        }

        if (Camera.main.orthographicSize != _currentCamSize)
        {
            Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, _currentCamSize, _camSizeChangeRate * Time.deltaTime);
        }
    }

    public void Update()
    {
        // Checks if zoom should end yet
        if (_inZoom && Time.time > _zoomEndTime)
        {
            _inZoom = false;
            _camera.orthographicSize = SIZE;
        }

        // Updates zoom level
        if (_inZoom)
        {
            _camera.orthographicSize = SIZE / _zoomDenominator(Time.time - (_zoomEndTime - ZOOM_PERIOD));
        }

        // Check if slowmo should end yet
        if (_inSlomo && Time.time > _slowmoEndTime)
        {
            _inSlomo = false;
            Time.timeScale = 1.0f;
        }
    }

    public void ChangeTarget(Transform t, float camSize, float transitionSpeed, float smoothingSpeed)
    {
        _target = t;

        _currentCamSize = camSize;

        _transitionSpeed = transitionSpeed;

        _smoothingSpeed = smoothingSpeed;

        _changeTarget = true;
    }

    public void Zoom()
    {
        if (_disableSlowmo)
        {
            return;
        }

        if (ZOOM_PERIOD < 0.0f)
        {
            Debug.LogError("Cannot zoom for less than 0 seconds! Tried to zoom for " + ZOOM_PERIOD + " seconds!");
            return;
        }
        if (ZOOM_SCALE < 1.0f)
        {
            Debug.LogError("Zoom max denominator must be at least 1! Tried to zoom with value of " + ZOOM_SCALE + "!");
            return;
        }
        _inZoom = true;
        _zoomEndTime = Time.time + ZOOM_PERIOD;
    }

    public void SlowTime()
    {
        if (_disableSlowmo)
        {
            return;
        }

        _inSlomo = true;
        _slowmoEndTime = Time.time + TIME_SLOW_PERIOD;
        Time.timeScale = TIME_SLOW_SCALE;
    }

    public void CancelSlomo()
    {
        Time.timeScale = 1.0f;
        _inSlomo = false;
    }
    
    public void DisableSlowMo()
    {
        _disableSlowmo = true;
    }

    public void EnableSlowMo()
    {
        _disableSlowmo = false;
    }

    private float _zoomDenominator(float timeOffset)
    {
        /*
         * Returns the value that the camera size should be divided by, based on the time since the zoom effect started.
         * Assumes that the zoom has started and that it is before the zoom is supposed to finish.
         * 
         * Return value is a quartic function in the form f(x)=-((b-1)/a^4)*(x-a)^4+b
         *   Where:
         *     x = timeOffset
         *     f(x) = Return value. Camera size will be: defaultZoom / f(x)
         *     a = ZOOM_PERIOD / 2, which is the turning point x of the graph
         *     b = ZOOM_SCALE, which is the turning point y of the graph
         *   The turning point is (a, b)
         *   The graph intersects at (0, 1)
         *   The graph is symmetrical and returns to f(x)=1 at x=ZOOM_PERIOD
         * 
         * The purpose of this function is to increase from 1 to ZOOM_SCALE, decrease back to 1, over the
         * domain [0,ZOOM_PERIOD]. A quartic function was used over a parabola because it's a sharper increase and
         * decrease.
         */

        float turningPointX = ZOOM_PERIOD / 2.0f;
        float turningPointY = ZOOM_SCALE;
        float a = -(turningPointY - 1) / Mathf.Pow(turningPointX, 4.0f);
        
        return a * Mathf.Pow(timeOffset - turningPointX, 4.0f) + turningPointY;
    }
}
