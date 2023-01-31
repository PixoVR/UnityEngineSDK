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
        [SerializeField] private float _airNeedleCorrect;
        [SerializeField] private float _airNeedleBroken;
        
        private AudioService _audioService;
        
        public override void Start()
        {
            base.Start();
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
                foreach (var model in correctModels)
                {
                    model.SetActive(!IsBroken);
                }
                foreach (var model in brokenModels)
                {
                    model.SetActive(IsBroken);
                }

                foreach (var model in offStateModels)
                {
                    model.SetActive(false);
                }
                
                if (IsBroken)
                {
                    _airNeedle.SetValue(_airNeedleBroken);
                    PlayFX();
                }
                else
                {
                
                    _airNeedle.SetValue(_airNeedleCorrect);
                }
            }
            else
            {
                foreach (var model in offStateModels)
                {
                    model.SetActive(true);
                }
            }
        }
        
        public void PlayFX()
        {
            _audioService.PlayFX(_sfxAirLeak);
        }
    }
}
