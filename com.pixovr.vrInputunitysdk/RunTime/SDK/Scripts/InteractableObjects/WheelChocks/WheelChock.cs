using Autohand;
using System;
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

    private void Awake()
    {
        _grabbable = GetComponent<Grabbable>();
        _rigidbody = GetComponent<Rigidbody>();
        FreezeChock();
    }

    private void Start()
    {
        _audioService = ServiceLocator.Resolve<AudioService>();
    }

    private void OnEnable()
    {
        _grabbable.OnGrabEvent += OnChockGrab;
        _grabbable.OnReleaseEvent += OnWheelChockReleased;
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
        UnfreezeChock();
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
            _currentWheelChockArea.SetWheelChock(this);

            OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.IsCorrect, _currentWheelChockArea.IsNearWheel);
            _audioService.PlayFX(_clipWheelChock);
        }

        else
        {
            OnWheelChockReleaseOnGround?.Invoke();
        }
    }

    public void SetChock(Vector3 position, Quaternion rotation)
    {
        transform.position = position;
        transform.rotation = rotation;
        FreezeChock();
    }

    public void RemoveIntersectWithArea(WheelChockArea wheelChockArea)
    {
        if (_currentWheelChockArea != wheelChockArea) return;
        
        wheelChockArea.Show();
        _currentWheelChockArea = null;
    }

    public void SetIntersectWithArea(WheelChockArea wheelChockArea)
    {
        if (!wheelChockArea.IsAvailable) return;

        _currentWheelChockArea = wheelChockArea;
        
        if (!IsGrabbing)
        {
            _currentWheelChockArea.Hide();
            _currentWheelChockArea.SetWheelChock(this);

            OnWheelChockReleaseOnArea?.Invoke(wheelChockArea.IsCorrect, wheelChockArea.IsNearWheel );
        }
    }

    public void SetInteractiveStatus(bool state)
    {
        _rigidbody.isKinematic = !state;
    }

    private void SetChockToArea(WheelChockArea wheelChockArea)
    {
        wheelChockArea.Hide();
        wheelChockArea.SetWheelChock(this);

        OnWheelChockReleaseOnArea?.Invoke(wheelChockArea.IsCorrect, wheelChockArea.IsNearWheel);
        _audioService.PlayFX(_clipWheelChock);
    }

    private void FreezeChock()
    {
        _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
    }
    
    private void UnfreezeChock()
    {
        _rigidbody.constraints = RigidbodyConstraints.None;
    }
}