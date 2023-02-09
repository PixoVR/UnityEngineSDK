using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Event;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class AirArrowsPedalsHandlerInteractable : InteractableClass
    {
        [SerializeField] private Pedal _pedal;

        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;

        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;

        [SerializeField] private int[] _psiRange;

        private int _currentPsiRangeIndex;

        private int _pumpingPsiValue = 90;

        private int _afterPumpingPsiValue = 120;

        private bool _isPedalPressed = false;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        public override void TurnOnOffState(bool turnOn)
        {
            base.TurnOnOffState(turnOn);

            if (turnOn)
            {
                _pedal.PedalPressed += OnPedalPressed;
            }

            else
            {
                _pedal.PedalPressed -= OnPedalPressed;

                _isPedalPressed = false;
            }
        }

        private void OnPedalPressed()
        {
            if (_isPedalPressed) return;

            _isPedalPressed = true;

            if (_psiRange[_currentPsiRangeIndex] <= _pumpingPsiValue)
            {
                _primaryAirNeedle.SetValue(_psiRange[_currentPsiRangeIndex],
                    new List<ValueAction>()
                    {
                        new ValueAction(_psiRange[_currentPsiRangeIndex], StartAirPumping)
                    });

                _secondaryAirNeedle.SetValue(_psiRange[_currentPsiRangeIndex] - SECONDARY_PSI_DIFFERENCE,
                    new List<ValueAction>()
                    {
                        new ValueAction(_psiRange[_currentPsiRangeIndex]  - SECONDARY_PSI_DIFFERENCE, StartAirPumping)
                    });
            }

            else
            {
                _primaryAirNeedle.SetValue(_psiRange[_currentPsiRangeIndex]);
                _secondaryAirNeedle.SetValue(_psiRange[_currentPsiRangeIndex] - SECONDARY_PSI_DIFFERENCE);
            }

            _currentPsiRangeIndex++;
        }
        private void StartAirPumping()
        {
            _secondaryAirNeedle.SetValue(_afterPumpingPsiValue);
            _primaryAirNeedle.SetValue(_afterPumpingPsiValue - SECONDARY_PSI_DIFFERENCE);
        }
    }
}
