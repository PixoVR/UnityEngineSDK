using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class FakePumping : InteractableClass
    {
        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;

        private const int SECONDARY_PSI_DIFFERENCE = 0;

        [SerializeField] private BrakePedal _breakPedal;

        private int _currentPSIValue = 90;

        /// <summary>
        /// Value after which the value stops falling by 5 psi per pump
        /// </summary>
        private int _minPSIRangeValue = 60;

        private int _pumpedDownPSIValue = 30;

        private int _defaultPumpPSIValue = 20;

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _breakPedal.PedalPumpedUp += OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown += OnBreakPedalPumpedDown;
            }

            else
            {
                _breakPedal.PedalPumpedUp -= OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown -= OnBreakPedalPumpedDown;
            }
        }

        private void OnBreakPedalPumpedDown()
        {
            _currentPSIValue -= _pumpedDownPSIValue;

            _primaryAirNeedle.SetValue(_currentPSIValue);
            _secondaryAirNeedle.SetValue(_currentPSIValue - SECONDARY_PSI_DIFFERENCE);
        }

        private void OnBreakPedalPumpedUp()
        {
            _currentPSIValue += _defaultPumpPSIValue;

            _primaryAirNeedle.SetValue(_currentPSIValue);
            _secondaryAirNeedle.SetValue(_currentPSIValue - SECONDARY_PSI_DIFFERENCE);
        }
    }
}