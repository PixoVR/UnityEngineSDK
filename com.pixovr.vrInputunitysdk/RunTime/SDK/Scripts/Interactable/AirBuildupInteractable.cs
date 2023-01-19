using System.Collections;
using System.Collections.Generic;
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
                    PlayFX();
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
