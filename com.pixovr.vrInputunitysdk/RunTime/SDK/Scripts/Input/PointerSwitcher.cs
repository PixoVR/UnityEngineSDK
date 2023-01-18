using Autohand;
using Autohand.Demo;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PointerSwitcher : MonoBehaviour
    {
        [SerializeField]
        private HandDistanceGrabber _pointGrab;

        [SerializeField]
        private XRHandControllerLink _controllerLink;

        [SerializeField]
        private XRHandControllerLink _pointerControllerLink;

        [SerializeField]
        private CommonButton pointerSwitchButton;

        [SerializeField]
        private CommonButton selectInput;
 
        private static bool _isPointing;
        private bool _isSelecting;

        private bool _buttonPressed;

        private void Update()
        {
            if (_controllerLink.ButtonPressed(pointerSwitchButton) && !_buttonPressed)
            {
                _buttonPressed = true;

                if (!_isPointing)
                {
                    _isPointing = true;

                    _pointGrab.StartPointing();
                }
                else
                {
                    _isPointing = false;

                    _pointGrab.StopPointing();
                }
            }

            if (!_controllerLink.ButtonPressed(pointerSwitchButton) && _buttonPressed)
            {
                _buttonPressed = false;
            }

            
            if (_controllerLink.ButtonPressed(selectInput) && !_isSelecting) {
                _isSelecting = true;
                _pointGrab.SelectTarget();
            }
            if (!_controllerLink.ButtonPressed(selectInput) && _isSelecting){
                _isSelecting = false;
                _pointGrab.CancelSelect();
            }
        }
        
        public void EnablePointer()
        {
            _isPointing = true;

            _pointGrab.StartPointing();
        }

        public void DisablePointer()
        {
            _isPointing = false;

            _pointGrab.StopPointing();
        }
    }
}
