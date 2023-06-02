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

    private const float MAX_DISTANCE = 25;
    private const float MIN_DISTANCE = 1;
    
    private Hand _currentSelectingHand;
    public bool IsPulling { get; internal set; }
    public bool IsTargeted { get; internal set; }
    private Transform _previousParent = null;
    private Quaternion _initialRotation;
    private InputListener _inputListener;

    public virtual void Awake()
    {
        _inputListener = ServiceLocator.Resolve<InputListener>();
    }

    private void OnEnable()
    {
        _distanceGrabbable.StartTargeting.AddListener(StartTargeting);
        _distanceGrabbable.StopTargeting.AddListener(StopTargeting);
    }

    private void OnDisable()
    {
        _distanceGrabbable.StartTargeting.RemoveListener(StartTargeting);
        _distanceGrabbable.StopTargeting.RemoveListener(StopTargeting);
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

        if (_inputListener.IsButtonPressed(_currentSelectingHand, CommonButton.triggerButton) && !IsPulling)
        {
            IsPulling = true;
            OnTriggerGrab(_currentSelectingHand, null);
        }

        if (!_inputListener.IsButtonPressed(_currentSelectingHand, CommonButton.triggerButton) && IsPulling)
        {
            IsPulling = false;
            OnTriggerReleased(_currentSelectingHand, null);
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
    

    public virtual void StartTargeting(Hand hand, Grabbable grabbable)
    {
        if (hand.holdingObj != null || IsPulling)
        {
            return;
        }

        _currentSelectingHand = hand;
        IsTargeted = true;
    }

    public virtual void StopTargeting(Hand hand, Grabbable grabbable)
    {
        if (IsPulling)
        {
            return;
        }
        _currentSelectingHand = null;
        IsTargeted = false;
    }
    
    public virtual void OnTriggerGrab(Hand hand, Grabbable grabbable)
    {
        if (hand.holdingObj != null)
        {
            return;
        }
        _previousParent = _transformToMove.parent;
        _initialRotation = _transformToMove.rotation;
        _transformToMove.parent = _currentSelectingHand.transform;
    }

    public virtual void OnTriggerReleased(Hand hand, Grabbable grabbable)
    {
        StopTargeting(hand, grabbable);
        _transformToMove.parent = _previousParent;
        if (_rotationOnRelease == RotationOnRelease.Initial)
        {
            _transformToMove.rotation = _initialRotation;
        }
        else if (_rotationOnRelease == RotationOnRelease.LookAtCamera)
        {
            if (Camera.main != null)
            {
                _transformToMove.LookAt(Camera.main.transform);
            }
        }
    }
}