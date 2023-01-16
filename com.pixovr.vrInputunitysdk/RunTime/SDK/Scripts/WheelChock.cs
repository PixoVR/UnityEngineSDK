using Autohand;
using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

public class WheelChock : MonoBehaviour
{
    [SerializeField] private Vector3 correctPosition;

    [SerializeField] private Vector3 brokenPosition;

    private Grabbable _grabbable;

    private Rigidbody _rigidbody;

    private WheelChockArea _currentWheelChockArea;

    public event Action OnWheelChockReleaseOnArea;

    public event Action OnWheelChockReleaseOnGround;

    private Vector3 _defaultPosition;

    private Vector3 _defaultRotation;

    private bool wheelChockInHand = false;

    private void Awake()
    {
        _grabbable = GetComponent<Grabbable>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _defaultPosition = transform.position;
        _defaultRotation = transform.rotation.eulerAngles;
    }

    private void OnEnable()
    {
        _grabbable.OnReleaseEvent += OnWheelChockReleased;
        _grabbable.OnGrabEvent += OnChockGrab;
    }


    private void OnDisable()
    {
        _grabbable.OnReleaseEvent -= OnWheelChockReleased;
        _grabbable.OnGrabEvent -= OnChockGrab;
    }

    public void SetBrokenPosition()
    {
        transform.position = brokenPosition;
        OnWheelChockReleaseOnGround?.Invoke();
    }

    public void SetCorrectPosition()
    {
        transform.position = correctPosition;
    }
    
    private void OnChockGrab(Hand hand, Grabbable grabbable)
    {
        wheelChockInHand = true;
    }

    private void OnWheelChockReleased(Hand hand, Grabbable grabbable)
    {
        wheelChockInHand = false;
        if (_currentWheelChockArea != null)
        {
            _currentWheelChockArea.gameObject.SetActive(false);

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke();

            _rigidbody.isKinematic = true;
        }
        else
        {
            OnWheelChockReleaseOnGround?.Invoke();

            transform.position = _defaultPosition;
            transform.eulerAngles = _defaultRotation;
        }
    }

    public void SetIntersectWithArea(WheelChockArea wheelChockArea)
    {
        _currentWheelChockArea = wheelChockArea;
        
        if (!wheelChockInHand)
        {
            _currentWheelChockArea.gameObject.SetActive(false);

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke();

            _rigidbody.isKinematic = true;
        }
    }

    public void SetInteractiveStatus(bool state)
    {
        _rigidbody.isKinematic = !state;
    }
}