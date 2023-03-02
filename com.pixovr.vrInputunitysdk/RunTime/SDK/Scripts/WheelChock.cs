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
    public ChockAreaParam ChockAreaParam { get; private set; }

    public event Action OnWheelChockReleaseOnGround;
    public event Action<ChockAreaParam> OnWheelChockReleaseOnArea;

    private AudioService _audioService;
    private Grabbable _grabbable;
    private Rigidbody _rigidbody;
    private WheelChockArea _currentWheelChockArea;
    private WheelChockArea _previousWheelChockArea;
    private int _countHandsOnChock;

    private Vector3 _defaultPosition;
    private Vector3 _defaultRotation;

    private void Awake()
    {
        _grabbable = GetComponent<Grabbable>();
        _rigidbody = GetComponent<Rigidbody>();
        FreezeChock();
    }

    private void Start()
    {
        _defaultPosition = transform.position;
        _defaultRotation = transform.rotation.eulerAngles;
        _audioService = ServiceLocator.Resolve<AudioService>();
        _previousWheelChockArea = _currentWheelChockArea;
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
        _previousWheelChockArea = _currentWheelChockArea;
        OnWheelChockReleaseOnGround?.Invoke();
    }

    public void SetCorrectPosition()
    {
        transform.position = correctTransform.position;
        _previousWheelChockArea = _currentWheelChockArea;
    }

    private void OnChockGrab(Hand hand, Grabbable grabbable)
    {
        UnfreezeChock();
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
        FreezeChock();

        if (_currentWheelChockArea != null)
        {
            _currentWheelChockArea.Hide();

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;
            ChockAreaParam = _currentWheelChockArea.AreaParameter;
            if (_previousWheelChockArea != _currentWheelChockArea)
            {
                OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.AreaParameter);
            }

            _audioService.PlayFX(_clipWheelChock);
        }

        else
        {
            OnWheelChockReleaseOnGround?.Invoke();

            transform.position = _defaultPosition;
            transform.eulerAngles = _defaultRotation;
        }

        _previousWheelChockArea = _currentWheelChockArea;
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
        ChockAreaParam = _currentWheelChockArea.AreaParameter;

        if (!IsGrabbing)
        {
            _currentWheelChockArea.Hide();

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.AreaParameter);
        }
    }

    private void FreezeChock()
    {
        _rigidbody.isKinematic = true;
        // _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
    }

    private void UnfreezeChock()
    {
        _rigidbody.isKinematic = false;
        // _rigidbody.constraints = RigidbodyConstraints.None;
    }

    public void SetGrabbableStatus(bool state)
    {
        _grabbable.enabled = state;
    }
}