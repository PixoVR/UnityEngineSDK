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
        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;
        [SerializeField] private ItemsEnum _psi60ItemEvent;

        private const int SECONDARY_PSI_DIFFERENCE = 5;
        private const float AIR_ALARM_VOLUME = 0.2f;

        [SerializeField] private BrakePedal _breakPedal;

        private int _currentPSIValue = 90;

        private AudioService _audioService;

        /// <summary>
        /// Value after which the value stops falling by 10 psi per pump
        /// </summary>
        private int _minPSIRangeValue = 60;

        private int _pumpedDownPSIValue = 30;

        private int _defaultPumpPSIValue = 20;

        private bool _lowAirAlarmFXPlayed;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _breakPedal.PedalPumpedUp += OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown += OnBreakPedalPumpedDown;
            }

            else
            {
                EventBetter.Raise(new AirBreakIndicationStateChange() { IsOn = false });
                _audioService.StopFx(_airAlarmSFX);
                
                _breakPedal.PedalPumpedUp -= OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown -= OnBreakPedalPumpedDown;
            }
        }

        private void OnBreakPedalPumpedDown()
        {
            if (_currentPSIValue <= _minPSIRangeValue)
            {
                _pumpedDownPSIValue = _defaultPumpPSIValue;

                if (!_lowAirAlarmFXPlayed)
                {
                    _breakPedal.PedalPumpedUp -= OnBreakPedalPumpedUp;
                    _breakPedal.PedalPumpedDown -= OnBreakPedalPumpedDown;
                    
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = _psi60ItemEvent
                    });
                    
                    _lowAirAlarmFXPlayed = true;

                    if (!IsBroken)
                    {
                        EventBetter.Raise(new AirBreakIndicationStateChange() { IsOn = true });
                        _audioService.PlayFX(_airAlarmSFX, AIR_ALARM_VOLUME, true);
                    }
                }
            }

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