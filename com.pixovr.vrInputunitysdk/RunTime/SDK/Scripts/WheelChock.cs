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
            _currentWheelChockArea.Show(false);
            _currentWheelChockArea.SetAvailable(false);

            SetWheelChockInArea(_currentWheelChockArea);
            ChockAreaParam = _currentWheelChockArea.AreaParameter;
            if (_previousWheelChockArea != _currentWheelChockArea)
            {
                OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.AreaParameter);
            }

            _audioService.PlayFX(_clipWheelChock);
        }

        _previousWheelChockArea = _currentWheelChockArea;
    }

    public void RemoveIntersectWithArea(WheelChockArea wheelChockArea)
    {
        wheelChockArea.Show(true);
        
        if (_currentWheelChockArea != wheelChockArea) return;
            
        // wheelChockArea.SetAvailable(true);
    }

    public void SetIntersectWithArea(WheelChockArea wheelChockArea)
    {
        if (!wheelChockArea.IsAvailable) return;

        if (_currentWheelChockArea != null)
        {
            _currentWheelChockArea.SetAvailable(true);
        }

        _currentWheelChockArea = wheelChockArea;
        ChockAreaParam = _currentWheelChockArea.AreaParameter;

        if (!IsGrabbing)
        {
            _currentWheelChockArea.SetAvailable(false);
            _currentWheelChockArea.Show(false);

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.AreaParameter);
        }
    }

    private void SetWheelChockInArea(WheelChockArea area)
    {
        transform.position = area.transform.position;
        transform.rotation = area.transform.rotation;
    }

    private void FreezeChock()
    {
        _rigidbody.isKinematic = true;
    }

    private void UnfreezeChock()
    {
        _rigidbody.isKinematic = false;
    }

    public void SetGrabbableStatus(bool state)
    {
        _grabbable.enabled = state;
    }
}