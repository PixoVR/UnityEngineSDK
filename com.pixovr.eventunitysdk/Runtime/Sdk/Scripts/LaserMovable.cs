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

    private const float MAX_DISTANCE = 25;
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
        _distanceGrabbable.StartTargeting.AddListener(StartTargeting);
        _distanceGrabbable.StopTargeting.AddListener(StopTargeting);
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
        _distanceGrabbable.StartTargeting.RemoveListener(StartTargeting);
        _distanceGrabbable.StopTargeting.RemoveListener(StopTargeting);
        _inputListener.TriggerPressed -= OnTriggerPressed;
        _inputListener.TriggerReleased -= OnTriggerReleased;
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

        // if (_inputListener.IsButtonPressed(_currentSelectingHand, CommonButton.triggerButton) && !IsPulling)
        // {
        //     IsPulling = true;
        //     OnTriggerGrab(_currentSelectingHand, null);
        // }
        //
        // if (!_inputListener.IsButtonPressed(_currentSelectingHand, CommonButton.triggerButton) && IsPulling)
        // {
        //     IsPulling = false;
        //     OnTriggerReleased(_currentSelectingHand, null);
        // }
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
        Debug.Log($"StartTargeting scene path {transform.parent.parent.name}");
        _currentSelectingHand = hand;
        IsTargeted = true;
    }

    private void OnTriggerPressed(Hand hand)
    {
        Debug.Log($"OnTriggerPressed scene path {transform.parent.parent.name} _currentSelectingHand {_currentSelectingHand}");
        if (hand == _currentSelectingHand && IsTargeted)
        {
            IsPulling = true;
            OnTriggerGrab(_currentSelectingHand, null);
        }
    }

    private void OnTriggerReleased(Hand hand)
    {
        Debug.Log($"OnTriggerReleased scene path {transform.parent.parent.name} _currentSelectingHand {_currentSelectingHand}");
        if (hand == _currentSelectingHand && IsTargeted)
        {
            IsPulling = false; 
            OnTriggerReleased(_currentSelectingHand, null);
        }
    }
    
    public virtual void StopTargeting(Hand hand, Grabbable grabbable)
    {
        if (IsPulling || _startedSelecting)
        {
            return;
        }
        Debug.Log($"StopTargeting scene path {transform.parent.parent.name}");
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
                if (_invertedForward)
                {
                    _transformToMove.rotation = Quaternion.LookRotation(_transformToMove.position - Camera.main.transform.position);
                }
                else
                {
                    _transformToMove.rotation = Quaternion.LookRotation(Camera.main.transform.position - _transformToMove.position);
                }
                //_transformToMove.LookAt(_invertedForward ? -Camera.main.transform : Camera.main.transform);
            }
        }
    }
}