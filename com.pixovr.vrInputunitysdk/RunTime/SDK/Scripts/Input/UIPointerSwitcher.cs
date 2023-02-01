using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Vrinput;
using UnityEngine;

public class UIPointerSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject _rightUIPointer;
    [SerializeField] private GameObject _leftUIPointer;
    [SerializeField] private PointerSwitcher _leftGrabPointerSwitcher;
    
    private void Start()
    {
        _leftGrabPointerSwitcher.OnStartPointing += OnLeftStartPointing;
        _leftGrabPointerSwitcher.OnStopPointing += OnLeftStopPointing;

        UpdateUILaserHand();
    }

    private void OnDestroy()
    {
        _leftGrabPointerSwitcher.OnStartPointing -= OnLeftStartPointing;
        _leftGrabPointerSwitcher.OnStopPointing -= OnLeftStopPointing;
    }

    private void OnLeftStartPointing()
    {
        UpdateUILaserHand();
    }
    
    private void OnLeftStopPointing()
    {
        UpdateUILaserHand();
    }

    private void UpdateUILaserHand()
    {
        _rightUIPointer.SetActive(!_leftGrabPointerSwitcher.IsPointing);
        _leftUIPointer.SetActive(_leftGrabPointerSwitcher.IsPointing);
    }
}
