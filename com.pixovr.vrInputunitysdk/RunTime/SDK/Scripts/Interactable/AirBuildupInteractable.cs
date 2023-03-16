using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class AirBuildupInteractable : InteractableClass
    {
        [SerializeField] protected GameObject[] offStateModels;
        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;

        private int _firstRange = 85;

        private int _psiValue = 100;

        private int _firstRangeTime = 5;

        private int _correctRangeTime;

        private int _brokenRangeTime = 60;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        private const int MIN_CORRECT_TIME = 25;
        private const int MAX_CORRECT_TIME = 45;

        private const int MIN_BROKEN_TIME = 46;
        private const int MAX_BROKEN_TIME = 60;

        private TimerInteractable _timerInteractable;
        
        private void Start()
        {
            _timerInteractable = ServiceLocator.Resolve<TimerInteractable>();
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _correctRangeTime = Random.Range(MIN_CORRECT_TIME, MAX_CORRECT_TIME);
                _brokenRangeTime = Random.Range(MIN_BROKEN_TIME, MAX_BROKEN_TIME);

                _primaryAirNeedle.MaxAnimationTime = _firstRangeTime;
                _secondaryAirNeedle.MaxAnimationTime = _firstRangeTime;

                _primaryAirNeedle.SetValue(_firstRange, new List<ValueAction>()
                {
                    new ValueAction(_firstRange,() =>
                    {
                        _primaryAirNeedle.MaxAnimationTime = (IsBroken ? _brokenRangeTime : _correctRangeTime) - _firstRangeTime;
                         _primaryAirNeedle.SetValue(_psiValue,new List<ValueAction>()
                         {
                             new ValueAction(_psiValue,() =>
                             {
                                 _timerInteractable.StopTimer();
                             })
                         });
                    }),
                });

                _secondaryAirNeedle.SetValue(_firstRange - SECONDARY_PSI_DIFFERENCE, new List<ValueAction>()
                {
                    new ValueAction(_firstRange - SECONDARY_PSI_DIFFERENCE,() =>
                    {
                          _secondaryAirNeedle.MaxAnimationTime = (IsBroken ? _brokenRangeTime : _correctRangeTime) - _firstRangeTime;

                         _secondaryAirNeedle.SetValue(_psiValue - SECONDARY_PSI_DIFFERENCE);
                    }),
                });
            }
            else
            {
                _primaryAirNeedle.MaxAnimationTime = 1;
                _secondaryAirNeedle.MaxAnimationTime = 1;
            }
        }
    }
}