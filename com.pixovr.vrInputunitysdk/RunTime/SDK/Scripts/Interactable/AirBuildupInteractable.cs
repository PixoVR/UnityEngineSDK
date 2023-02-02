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

        private int _firstRangeTime = 4;

        private int _correctRangeTime = 45;

        private int _brokenRangeTime = 25;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        public override void Interactive(bool state)
        {
            IsActive = state;
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _primaryAirNeedle.MaxAnimationTime = _firstRangeTime;
                _secondaryAirNeedle.MaxAnimationTime = _firstRangeTime;

                _primaryAirNeedle.SetValue(_firstRange, new List<ValueAction>()
                {
                    new ValueAction(_firstRange,() =>
                    {
                          _primaryAirNeedle.MaxAnimationTime = IsBroken ? _brokenRangeTime : _correctRangeTime;

                         _primaryAirNeedle.SetValue(_psiValue);
                    }),
                });

                _secondaryAirNeedle.SetValue(_firstRange - SECONDARY_PSI_DIFFERENCE, new List<ValueAction>()
                {
                    new ValueAction(_firstRange - SECONDARY_PSI_DIFFERENCE,() =>
                    {
                          _secondaryAirNeedle.MaxAnimationTime = IsBroken ? _brokenRangeTime : _correctRangeTime;

                         _secondaryAirNeedle.SetValue(_psiValue - SECONDARY_PSI_DIFFERENCE);
                    }),
                });
            }
        }
    }
}