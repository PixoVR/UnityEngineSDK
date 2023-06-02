using System.Collections;
using System.Collections.Generic;
using Autohand;
using Autohand.Demo;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

public class InputListener : MonoBehaviour
{
    [SerializeField] private XRHandControllerLink _rightController;
    [SerializeField] private XRHandControllerLink _leftController;

    private bool _buttonPressed;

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
