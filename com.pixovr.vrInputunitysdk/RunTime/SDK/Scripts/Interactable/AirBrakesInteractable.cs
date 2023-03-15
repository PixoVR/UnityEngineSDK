using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class AirBrakesInteractable : InteractableClass
    {
        [SerializeField] protected GameObject[] offStateModels;
        [SerializeField] private string _sfxAirLeak;
        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;
        [SerializeField] private float _airNeedleCorrect;
        [SerializeField] private float _airNeedleBroken;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        private AudioService _audioService;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
        }

        public override void TurnOnOffState(bool isTurnOn)
        {
            if (isTurnOn)
            {
                if (IsBroken)
                {
                    _primaryAirNeedle.SetValue(_airNeedleBroken);
                    _secondaryAirNeedle.SetValue(_airNeedleBroken - SECONDARY_PSI_DIFFERENCE);

                    _audioService.PlayFX(_sfxAirLeak, true);
                }
                else
                {
                    _primaryAirNeedle.SetValue(_airNeedleCorrect);
                    _secondaryAirNeedle.SetValue(_airNeedleCorrect - SECONDARY_PSI_DIFFERENCE);
                }
            }
            
            else
            {
                _audioService.StopFx(_sfxAirLeak);
            }
        }
    }
}
