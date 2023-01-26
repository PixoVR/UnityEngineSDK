using System;
using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class LowAirAlarm : InteractableClass
    {
        [SerializeField] private string _airAlarmSFX;
        [SerializeField] private ObjectAxisRotator _airNeedle;
        [SerializeField] private int _airNeedleCorrect;
        [SerializeField] private int _airNeedleBroken;
        private AudioService _audioService;

        [SerializeField]
        private BrakePedal _breakPedal;

        private int _currentPSIValue = 90;

        private int _psiRangeValue = 60;

        private int _pumpedDownPSIValue = 25;

        private int _pumpedUpPSIValue = 20;

        private bool _lowAirAlarmFXPlayed;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public override void TurnOnOffState(bool state)
        {
            _currentPSIValue = _airNeedleCorrect;

            if (state)
            {
                if (IsBroken)
                {
                    _airNeedle.SetValue(_airNeedleBroken);
                }
                else
                {
                    _breakPedal.PedalPumpedUp += OnBreakPedalPumpedUp;
                    _breakPedal.PedalPumpedDown += OnBreakPedalPumpedDown;

                    _airNeedle.SetValue(_currentPSIValue);
                }
            }

            else
            {
                _breakPedal.PedalPumpedUp -= OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown -= OnBreakPedalPumpedDown;
            }
        }

        private void OnBreakPedalPumpedDown()
        {
            if (_currentPSIValue <= _psiRangeValue)
            {
                _pumpedDownPSIValue = _pumpedUpPSIValue;

                if (!_lowAirAlarmFXPlayed)
                {
                    _lowAirAlarmFXPlayed = true;

                    _audioService.PlayFX(_airAlarmSFX, true);
                }
            }

            _currentPSIValue -= _pumpedDownPSIValue;

            _airNeedle.SetValue(_currentPSIValue);
        }

        private void OnBreakPedalPumpedUp()
        {
            _currentPSIValue += _pumpedUpPSIValue;

            _airNeedle.SetValue(_currentPSIValue);
        }
    }
}
