using Autohand;
using System;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

public class WheelChock : MonoBehaviour
{
    [SerializeField] private Transform correctTransform;
    [SerializeField] private Transform brokenTransform;
    [SerializeField] private string _clipWheelChock;

    public bool IsGrabbing { get; private set; } = false;

    public event Action<bool, bool> OnWheelChockReleaseOnArea;
    public event Action OnWheelChockReleaseOnGround;

    private AudioService _audioService;
    private Grabbable _grabbable;
    private Rigidbody _rigidbody;
    private WheelChockArea _currentWheelChockArea;
    private int _countHandsOnChock;

    private Vector3 _defaultPosition;
    private Vector3 _defaultRotation;

    private void Awake()
    {
        _grabbable = GetComponent<Grabbable>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _defaultPosition = transform.position;
        _defaultRotation = transform.rotation.eulerAngles;
        _audioService = ServiceLocator.Resolve<AudioService>();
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
        transform.position = brokenTransform.position;
        OnWheelChockReleaseOnGround?.Invoke();
    }

    public void SetCorrectPosition()
    {
        transform.position = correctTransform.position;
    }
    
    private void OnChockGrab(Hand hand, Grabbable grabbable)
    {
        IsGrabbing = true;
        _countHandsOnChock++;
    }

    private void OnWheelChockReleased(Hand hand, Grabbable grabbable)
    {
        if (_countHandsOnChock > 1)
        {
            _countHandsOnChock--;
            return;
        }

        IsGrabbing = false;
        _countHandsOnChock--;
        
        if (_currentWheelChockArea != null)
        {
            _currentWheelChockArea.Hide();

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.IsCorrect, _currentWheelChockArea.IsNearWheel);
            _audioService.PlayFX(_clipWheelChock);
        }

        else
        {
            OnWheelChockReleaseOnGround?.Invoke();

            transform.position = _defaultPosition;
            transform.eulerAngles = _defaultRotation;
        }
    }

    public void RemoveIntersectWithArea(WheelChockArea wheelChockArea)
    {
        if (_currentWheelChockArea != wheelChockArea) return;

        wheelChockArea.Show();
    }

    public void SetIntersectWithArea(WheelChockArea wheelChockArea)
    {
        if (!wheelChockArea.IsAvailable) return;

        _currentWheelChockArea = wheelChockArea;
        
        if (!IsGrabbing)
        {
            _currentWheelChockArea.Hide();

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke(wheelChockArea.IsCorrect, wheelChockArea.IsNearWheel );
        }
    }

    public void SetInteractiveStatus(bool state)
    {
        _rigidbody.isKinematic = !state;
    }
}