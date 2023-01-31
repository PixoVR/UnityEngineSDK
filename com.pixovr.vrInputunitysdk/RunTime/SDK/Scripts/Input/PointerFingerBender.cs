using System;
using System.Linq;
using Autohand.Demo;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PointerFingerBender : MonoBehaviour
    {
        public event Action OnFolded;
        
        [SerializeField] private XRHandControllerLink _thisHand;
        [SerializeField] private PointerFingerBender _anotherHandFingerBender;
        [SerializeField] private CommonButton[] _inputButtons;
        [SerializeField] private float[] _bendOffsets = new float[5];
        
        [Tooltip("Whether to unfold this hand when another is folded")]
        [SerializeField] private bool _unfoldOnOtherHandFolded = false;

        private bool _isPressed;
        private bool _isHeld;

        private void OnEnable()
        {
            _anotherHandFingerBender.OnFolded += OnAnotherHandFolded;
        }

        private void OnDisable()
        {
            _anotherHandFingerBender.OnFolded -= OnAnotherHandFolded;
        }
        
        private void Update()
        {
            if (!_isPressed && AnyInputButtonPressed())
            {
                _isPressed = true;

                UpdateFingers();

                _isHeld = !_isHeld;
            }

            else if (_isPressed && !AnyInputButtonPressed())
            {
                _isPressed = false;
            }
        }

        private void UpdateFingers()
        {
            if (_isHeld)
            {
                ReleaseFingers();
            }

            else
            {
                FoldFingers();
                OnFolded?.Invoke();
            }
        }

        private void FoldFingers()
        {
            for (int i = 0; i < _thisHand.hand.fingers.Length; i++)
            {
                _thisHand.hand.fingers[i].bendOffset += _bendOffsets[i];
            }
        }

        private void ReleaseFingers()
        {
            for (int i = 0; i < _thisHand.hand.fingers.Length; i++)
            {
                _thisHand.hand.fingers[i].bendOffset -= _bendOffsets[i];
            }
        }
        
        private bool AnyInputButtonPressed()
        {
            return _inputButtons.Any(button => _thisHand.ButtonPressed(button));
        }
        
        private void OnAnotherHandFolded()
        {
            if (_unfoldOnOtherHandFolded)
            {
                if (_isHeld)
                {
                    ReleaseFingers();
                    _isHeld = false;
                }
            }
        }
    }
}
