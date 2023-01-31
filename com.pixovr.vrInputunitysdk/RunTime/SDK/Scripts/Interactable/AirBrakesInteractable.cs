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
        [SerializeField] private ObjectAxisRotator _airNeedle;
        [SerializeField] private float _airNeedleCorrect;
        [SerializeField] private float _airNeedleBroken;

        private AudioService _audioService;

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
                if (IsBroken)
                {
                    _airNeedle.SetValue(_airNeedleBroken);

                    _audioService.PlayFX(_sfxAirLeak, true);
                }
                else
                {

                    _airNeedle.SetValue(_airNeedleCorrect);
                }
            }
        }
    }
}
