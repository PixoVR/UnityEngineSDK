using Autohand;
using System;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

public class WheelChock : MonoBehaviour
{
    [SerializeField] private Vector3 correctPosition;

    [SerializeField] private Vector3 brokenPosition;
    [SerializeField] private AudioService _audioService;
    [SerializeField] private string _clipWheelChock;

    private Grabbable _grabbable;

    private Rigidbody _rigidbody;

    private WheelChockArea _currentWheelChockArea;

    public event Action<bool> OnWheelChockReleaseOnArea;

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
            _currentWheelChockArea.Hide();

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.IsCorrect);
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
        
        if (!wheelChockInHand)
        {
            _currentWheelChockArea.Hide();

            transform.position = _currentWheelChockArea.transform.position;
            transform.rotation = _currentWheelChockArea.transform.rotation;

            OnWheelChockReleaseOnArea?.Invoke(wheelChockArea.IsCorrect);
            
            
        }
    }

    public void SetInteractiveStatus(bool state)
    {
        _rigidbody.isKinematic = !state;
    }
}