using Autohand.Demo;
using PixoVR.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class ControllerInputHandler : MonoBehaviour
    {
        [SerializeField]
        private XRHandControllerLink _controllerLink;

        [SerializeField]
        private CommonButton _inputButton;

        private bool _buttonPressed;

        private void Update()
        {
            if (_controllerLink.ButtonPressed(_inputButton) && !_buttonPressed)
            {
                _buttonPressed = true;

                EventBetter.Raise(new InputEvent()
                {
                    Button = _inputButton
                }); 
            }

            if (!_controllerLink.ButtonPressed(_inputButton) && _buttonPressed)
            {
                _buttonPressed = false;
            }
        }
    }

    public class InputEvent
    {
        public CommonButton Button { get; set; }
    }
}
