using Autohand;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class HandTouchUIButton : MonoBehaviour
{
    [NaughtyAttributes.HideIf("startUnpress")]
    public bool startPress = false;

    [NaughtyAttributes.HideIf("startPress")]
    public bool startUnpress = false;

    public HandTouchEvent touchEvent;
    public Transform button;
    public Vector3 pressOffset;
    public bool toggle = true;

    bool pressed = false;

    private void Start()
    {
        if (startPress)
            PressButton(null);
        else if (startUnpress)
            ReleaseButton(null);
    }

    void OnEnable()
    {
        touchEvent.HandStartTouchEvent += OnTouch;
        touchEvent.HandStopTouchEvent += OnUntouch;
    }

    void OnDisable()
    {
        touchEvent.HandStartTouchEvent -= OnTouch;
        touchEvent.HandStopTouchEvent -= OnUntouch;
    }

    void OnTouch(Hand hand)
    {
        if (toggle)
        {
            if (!pressed)
                PressButton(hand);
            else if (pressed)
                ReleaseButton(hand);
        }
        else if (!pressed)
            PressButton(hand);
    }

    void OnUntouch(Hand hand)
    {
        if (pressed && !toggle)
            ReleaseButton(hand);
    }

    void PressButton(Hand hand)
    {
        if (!pressed)
            button.localPosition += pressOffset;
        pressed = true;
        ExecuteEvents.Execute(button.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
    }

    void ReleaseButton(Hand hand)
    {
        if (pressed)
            button.localPosition -= pressOffset;
        pressed = false;
    }
}