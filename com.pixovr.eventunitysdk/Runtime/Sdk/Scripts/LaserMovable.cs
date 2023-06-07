using System;
using System.Collections;
using System.Collections.Generic;
using Autohand;
using Autohand.Demo;
using PixoVR.Core;
using PixoVR.Event;
using Sirenix.OdinInspector;
using UnityEngine;

public enum RotationOnRelease
{
    None,
    Initial,
    LookAtCamera
}

[RequireComponent(typeof(DistanceGrabbable))]
public class LaserMovable : MonoBehaviour
{
    [SerializeField] private Transform _transformToMove;
    [SerializeField] private DistanceGrabbable _distanceGrabbable;
    [SerializeField] private RotationOnRelease _rotationOnRelease = RotationOnRelease.Initial;
    [SerializeField] private float _zoomInSpeed = 2;
    [SerializeField] private bool _invertedForward = true;

    private const float MAX_DISTANCE = 15;
    private const float MIN_DISTANCE = 1;
    
    private Hand _currentSelectingHand;
    public bool IsPulling { get; internal set; }
    public bool IsTargeted { get; internal set; }
    private Transform _previousParent = null;
    private Quaternion _initialRotation;
    private InputListener _inputListener;

    private bool _startedSelecting = false;

    public virtual void Awake()
    {
        _inputListener = ServiceLocator.Resolve<InputListener>();
    }

    private void OnEnable()
    {
        _distanceGrabbable.StartTargeting.AddListener(OnStartTargeting);
        _distanceGrabbable.StopTargeting.AddListener(OnStopTargeting);
        _distanceGrabbable.StartSelecting.AddListener((Hand hand, Grabbable grabbable) =>
        {
            Debug.Log($"StartSelecting scene path {transform.parent.parent.name}");
            _startedSelecting = true;
        });
        _distanceGrabbable.StopSelecting.AddListener((Hand hand, Grabbable grabbable) =>
        {
            Debug.Log($"StopSelecting scene path {transform.parent.parent.name}");
            _startedSelecting = false;
        });
        _inputListener.TriggerPressed += OnTriggerPressed;
        _inputListener.TriggerReleased += OnTriggerReleased;
    }

    private void OnDisable()
    {
        _distanceGrabbable.StartTargeting.RemoveListener(OnStartTargeting);
        _distanceGrabbable.StopTargeting.RemoveListener(OnStopTargeting);
        _inputListener.TriggerPressed -= OnTriggerPressed;
        _inputListener.TriggerReleased -= OnTriggerReleased;
        
        if (_currentSelectingHand != null)
        {
            OnTriggerReleased(_currentSelectingHand);
        }

        IsPulling = false;
        IsTargeted = false;
        _currentSelectingHand = null;
    }

    private void Update()
    {
        if (!IsTargeted)
        {
            return;
        }

        if (IsPulling)
        {
            float yAxis = GetCurrentHandYAxis();
            if (yAxis != 0)
            {
                MoveAlongRay(yAxis);
            }
        }
    }

    private void MoveAlongRay(float moveDirection)
    {
        float distance = Vector3.Distance(_currentSelectingHand.transform.position, _transformToMove.position);
        float deltaMove = -moveDirection * Time.deltaTime * _zoomInSpeed;
        
        if (distance >= MAX_DISTANCE && deltaMove < 0)
        {
            return;
        }
        
        if (distance <= MIN_DISTANCE && deltaMove > 0)
        {
            return;
        }
        
        _transformToMove.Translate((_currentSelectingHand.transform.position - _transformToMove.position) * deltaMove,
            Space.World);
    }
    

    private float GetCurrentHandYAxis()
    {
        return _inputListener.GetAxis(_currentSelectingHand).y;
    }
    

    private void OnStartTargeting(Hand hand, Grabbable grabbable)
    {
        if (hand.holdingObj != null || IsPulling)
        {
            return;
        }
        Debug.Log($"StartTargeting scene path {transform.parent.parent.name}");
        _currentSelectingHand = hand;
        IsTargeted = true;
        StartTargeting();
    }

    public virtual void StartTargeting()
    {
    }

    private void OnStopTargeting(Hand hand, Grabbable grabbable)
    {
        if (IsPulling || _startedSelecting)
        {
            return;
        }
        Debug.Log($"StopTargeting scene path {transform.parent.parent.name}");
        _currentSelectingHand = null;
        IsTargeted = false;
        StopTargeting();
    }
    
    public virtual void StopTargeting()
    {
    }
    
    public virtual void OnTriggerGrab(Hand hand, Grabbable grabbable)
    {
        if (hand.holdingObj != null)
        {
            return;
        }
        IsPulling = true;
        _previousParent = _transformToMove.parent;
        _initialRotation = _transformToMove.rotation;
        _transformToMove.SetParent(_currentSelectingHand.transform);
    }

    public virtual void OnTriggerReleased(Hand hand, Grabbable grabbable)
    {
        IsPulling = false; 
        OnStopTargeting(hand, grabbable);
        _transformToMove.SetParent(_previousParent);
        if (_rotationOnRelease == RotationOnRelease.Initial)
        {
            _transformToMove.rotation = _initialRotation;
        }
        else if (_rotationOnRelease == RotationOnRelease.LookAtCamera)
        {
            if (Camera.main != null)
            {
                Vector3 lookPosition = _transformToMove.position - Camera.main.transform.position;
                //don't change the up vector
                lookPosition.y = 0;
                if (_invertedForward)
                {
                    _transformToMove.rotation = Quaternion.LookRotation(lookPosition);
                }
                else
                {
                    _transformToMove.rotation = Quaternion.LookRotation(Vector3.Scale(lookPosition, new Vector3(-1, -1, -1)));
                }
            }
        }
    }
    
    
    private void OnTriggerPressed(Hand hand)
    {
        Debug.Log($"OnTriggerPressed scene path {transform.parent.parent.name} _currentSelectingHand {_currentSelectingHand}");
        if (hand == _currentSelectingHand && IsTargeted)
        {
            OnTriggerGrab(_currentSelectingHand, null);
        }
    }

    private void OnTriggerReleased(Hand hand)
    {
        Debug.Log($"OnTriggerReleased scene path {transform.parent.parent.name} _currentSelectingHand {_currentSelectingHand}");
        if (hand == _currentSelectingHand && IsTargeted)
        {
            OnTriggerReleased(_currentSelectingHand, null);
        }
    }
}