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
        [SerializeField] private AudioClip _sfxAirLeak;
        [SerializeField] private ObjectAxisRotator _airNeedle;

        private int _firstRange = 85;

        private int _psiValue = 100;

        private int _firstRangeTime = 4;

        private int _correctRangeTime = 45;

        private int _brokenRangeTime = 25;

        public override void Interactive(bool state)
        {
            IsActive = state;
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _airNeedle.MaxAnimationTime = _firstRangeTime;

                _airNeedle.SetValue(_firstRange, new List<ValueAction>()
                {
                    new ValueAction(_firstRange,() =>
                    {
                          _airNeedle.MaxAnimationTime = IsBroken ? _brokenRangeTime : _correctRangeTime;

                         _airNeedle.SetValue(_psiValue);
                    }),
                });
            }
        }
    }
}