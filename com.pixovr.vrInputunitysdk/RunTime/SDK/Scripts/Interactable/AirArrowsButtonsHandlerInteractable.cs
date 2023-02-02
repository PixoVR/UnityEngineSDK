using _Project.Scripts.InteractableObjects.Buttons;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Event;
using System;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class AirArrowsButtonsHandlerInteractable : InteractableClass
    {
        [SerializeField] private ButtonHandler _brakeButton;
        [SerializeField] private ButtonHandler _trailerSuplyButton;

        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;

        [SerializeField] private int[] _brakeButtonPsiRange;

        [SerializeField] private int[] _trailerSuplyButtonPsiRange;

        private int _currentBrakeButtonPsiRangeIndex;

        private int _currentTrailerSuplyButtonRangeIndex;

        private bool _isTrailerSupplyButtonPressed;

        private bool _isBrakeButtonPressed;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        public override void TurnOnOffState(bool turnOn)
        {
            base.TurnOnOffState(turnOn);

            if (turnOn)
            {
                _brakeButton.OnPressed += OnBrakeButtonButtonPressed;
                _trailerSuplyButton.OnPressed += OnTrailerSuplyButtonPressed;
            }

            else
            {
                _brakeButton.OnPressed -= OnBrakeButtonButtonPressed;
                _trailerSuplyButton.OnPressed -= OnTrailerSuplyButtonPressed;

                _isTrailerSupplyButtonPressed = false;
                _isBrakeButtonPressed = false;
            }
        }

        private void OnTrailerSuplyButtonPressed(bool isPressed)
        {
            if (_isTrailerSupplyButtonPressed) return;

            _isTrailerSupplyButtonPressed = true;

            if (isPressed)
            {
                _primaryAirNeedle.SetValue(_trailerSuplyButtonPsiRange[_currentTrailerSuplyButtonRangeIndex]);
                _secondaryAirNeedle.SetValue(_trailerSuplyButtonPsiRange[_currentTrailerSuplyButtonRangeIndex] - SECONDARY_PSI_DIFFERENCE);

                _currentTrailerSuplyButtonRangeIndex++;
            }
        }

        private void OnBrakeButtonButtonPressed(bool isPressed)
        {
            if (_isBrakeButtonPressed) return;

            _isBrakeButtonPressed = true;

            if (isPressed)
            {
                _primaryAirNeedle.SetValue(_brakeButtonPsiRange[_currentBrakeButtonPsiRangeIndex]);
                _secondaryAirNeedle.SetValue(_brakeButtonPsiRange[_currentBrakeButtonPsiRangeIndex] - SECONDARY_PSI_DIFFERENCE);

                _currentBrakeButtonPsiRangeIndex++;
            }
        }
    }
}
