using Autohand.Demo;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PointerFingerBender : MonoBehaviour
    {
        [SerializeField]
        private XRHandControllerLink _controllerLink;

        [SerializeField]
        private XRHandControllerLink _pointerControllerLink;

        [SerializeField]
        private CommonButton _inputButton;

        [SerializeField]
        private float[] bendOffsets = new float[5];

        private bool _isPressed;

        private static bool _isHolded;

        private void Update()
        {
            if (!_isPressed && _controllerLink.ButtonPressed(_inputButton))
            {
                _isPressed = true;

                UpdateFingers();

                _isHolded = !_isHolded;
            }

            else if (_isPressed && !_controllerLink.ButtonPressed(_inputButton))
            {
                _isPressed = false;
            }
        }

        private void UpdateFingers()
        {
            if (_isHolded)
            {
                ReleaseFingers();
            }

            else
            {
                HoldFingers();
            }
        }

        private void HoldFingers()
        {
            for (int i = 0; i < _pointerControllerLink.hand.fingers.Length; i++)
            {
                _pointerControllerLink.hand.fingers[i].bendOffset += bendOffsets[i];
            }
        }

        private void ReleaseFingers()
        {
            for (int i = 0; i < _pointerControllerLink.hand.fingers.Length; i++)
            {
                _pointerControllerLink.hand.fingers[i].bendOffset -= bendOffsets[i];
            }
        }
    }
}
