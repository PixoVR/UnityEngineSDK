using System;
using System.Collections;
using System.Collections.Generic;
using Autohand;
using Autohand.Demo;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

public class InputListener : MonoBehaviour
{
    public event Action<Hand> TriggerPressed;
    public event Action<Hand> TriggerReleased;
    
    [SerializeField] private XRHandControllerLink _rightController;
    [SerializeField] private XRHandControllerLink _leftController;

    private bool _rightTriggerPressed;
    private bool _leftTriggerPressed;

    public bool IsButtonPressed(Hand hand, CommonButton button)
    {
        if (_rightController.hand == hand && _rightController.ButtonPressed(button))
        {
            return true;
        }
    
        if (_leftController.hand == hand && _leftController.ButtonPressed(button))
        {
            return true;
        }
    
        return false;
    }

    private void Update()
    {
        if (_rightController.ButtonPressed(CommonButton.triggerButton) && !_rightTriggerPressed)
        {
            _rightTriggerPressed = true;
            TriggerPressed?.Invoke(_rightController.hand);
        }
        if (!_rightController.ButtonPressed(CommonButton.triggerButton) && _rightTriggerPressed)
        {
            _rightTriggerPressed = false;
            TriggerReleased?.Invoke(_rightController.hand);
        }
        
        if (_leftController.ButtonPressed(CommonButton.triggerButton) && !_leftTriggerPressed)
        {
            _leftTriggerPressed = true;
            TriggerPressed?.Invoke(_leftController.hand);
        }
        if (!_leftController.ButtonPressed(CommonButton.triggerButton) && _leftTriggerPressed)
        {
            _leftTriggerPressed = false;
            TriggerReleased?.Invoke(_leftController.hand);
        }
    }

    public Vector2 GetAxis(Hand hand)
    {
        if (_rightController.hand == hand )
        {
            return _rightController.GetAxis2D(Common2DAxis.primaryAxis);
        }
    
        if (_leftController.hand == hand)
        {
            return _leftController.GetAxis2D(Common2DAxis.primaryAxis);
        }
    
        return Vector2.zero;
    }
}
