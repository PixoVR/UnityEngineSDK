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

        private AudioService _audioService;

        private int _firstRange = 85;

        private int _lastPSIRange = 100;

        private float _currentPSIValue;

        private int _firstRangeTime = 5;

        private int _secondRangeTime = 45;

        private int _secondBrokenRangeTime = 25;

        private bool _isExpectedPSIReached;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _airNeedle.MaxAnimationTime = _firstRangeTime;

                _airNeedle.SetValue(_firstRange);

                StartCoroutine(MoveByPSIRanges());
            }
        }


        //ADD AFTER VALUE ADDING IN ROTATOR
        private void Update()
        {
            return;

            _currentPSIValue = _airNeedle.GetValue();

            if (_isExpectedPSIReached) return;

            if (_currentPSIValue == _firstRange)
            {
                _airNeedle.MaxAnimationTime = IsBroken ? _secondBrokenRangeTime : _secondRangeTime;

                _airNeedle.SetValue(_lastPSIRange);
            }

            if (_currentPSIValue == _lastPSIRange)
            {
                _isExpectedPSIReached = true;
            }
        }

        //TODO REMOVE AFTER VALUE ADDING IN ROTATOR
        private IEnumerator MoveByPSIRanges()
        {
            yield return new WaitForSeconds(_firstRangeTime);

            _airNeedle.MaxAnimationTime = IsBroken ? _secondBrokenRangeTime : _secondRangeTime;

            _airNeedle.SetValue(_lastPSIRange);
        }


        public void PlayFX()
        {
            _audioService.PlayFX(_sfxAirLeak);
        }
    }
}