using System;
using System.Linq;
using Autohand;
using Autohand.Demo;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PointerSwitcher : MonoBehaviour
    {
        public event Action OnStartPointing;
        public event Action OnStopPointing;
        
        [SerializeField] private HandDistanceGrabber _pointGrab;
        [SerializeField] private XRHandControllerLink _thisHand;
        [SerializeField] private PointerSwitcher _anotherHand;
        [SerializeField] private CommonButton[] _pointerSwitchButtons;
        [SerializeField] private CommonButton _selectInput;
        
        private bool _isSelecting;
        public bool IsPointing { get; private set; }

        public bool ButtonPressed { get; private set; }

        private void OnEnable()
        {
            _anotherHand.OnStartPointing += OnAnotherHandPointerSwitched;
        }

        private void OnDisable()
        {
            _anotherHand.OnStartPointing -= OnAnotherHandPointerSwitched;
        }
        
        private void Update()
        {
            if (AnyPointerSwitchButtonPressed() && !ButtonPressed)
            {
                ButtonPressed = true;

                if (!IsPointing)
                {
                    EnablePointer();
                }
                else
                {
                    DisablePointer();
                }
            }

            if (!AnyPointerSwitchButtonPressed() && ButtonPressed)
            {
                ButtonPressed = false;
            }

            
            if (_thisHand.ButtonPressed(_selectInput) && !_isSelecting) 
            {
                _isSelecting = true;
                _pointGrab.SelectTarget();
            }
            if (!_thisHand.ButtonPressed(_selectInput) && _isSelecting)
            {
                _isSelecting = false;
                _pointGrab.CancelSelect();
            }
        }

        private bool AnyPointerSwitchButtonPressed()
        {
            return _pointerSwitchButtons.Any(button => _thisHand.ButtonPressed(button));
        }

        private void OnAnotherHandPointerSwitched()
        {
            DisablePointer();
        }

        public void EnablePointer()
        {
            IsPointing = true;
            _pointGrab.StartPointing();
            OnStartPointing?.Invoke();
        }

        public void DisablePointer()
        {
            IsPointing = false;
            _pointGrab.StopPointing();
            OnStopPointing?.Invoke();
        }
    }
}
