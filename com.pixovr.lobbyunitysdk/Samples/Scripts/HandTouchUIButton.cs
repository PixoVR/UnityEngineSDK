using Autohand;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class HandTouchUIButton : MonoBehaviour
{
    [SerializeField] private bool _startPress = false;
    [SerializeField] private  bool _startUnpress = false;
    [SerializeField] private  HandTouchEvent _touchEvent;
    [SerializeField] private  Transform _button;
    [SerializeField] private  Vector3 _pressOffset;
    [SerializeField] private  bool _toggle = true;

    private bool _pressed = false;

    private void Start()
    {
        if (_startPress)
            PressButton(null);
        else if (_startUnpress)
            ReleaseButton(null);
    }

    void OnEnable()
    {
        _touchEvent.HandStartTouchEvent += OnTouch;
        _touchEvent.HandStopTouchEvent += OnUntouch;
    }

    void OnDisable()
    {
        _touchEvent.HandStartTouchEvent -= OnTouch;
        _touchEvent.HandStopTouchEvent -= OnUntouch;
    }

    void OnTouch(Hand hand)
    {
        if (_toggle)
        {
            if (!_pressed)
                PressButton(hand);
            else if (_pressed)
                ReleaseButton(hand);
        }
        else if (!_pressed)
            PressButton(hand);
    }

    void OnUntouch(Hand hand)
    {
        if (_pressed && !_toggle)
            ReleaseButton(hand);
    }

    void PressButton(Hand hand)
    {
        if (!_pressed)
            _button.localPosition += _pressOffset;
        _pressed = true;
        ExecuteEvents.Execute(_button.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
    }

    void ReleaseButton(Hand hand)
    {
        if (_pressed)
            _button.localPosition -= _pressOffset;
        _pressed = false;
    }
}