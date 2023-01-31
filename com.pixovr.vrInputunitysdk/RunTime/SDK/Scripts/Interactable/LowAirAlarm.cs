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
        [SerializeField] private AudioClip _airAlarmSFX;
        [SerializeField] private ObjectAxisRotator _airNeedle;
        [SerializeField] private float _airNeedleCorrect;
        [SerializeField] private float _airNeedleBroken;
        private AudioService _audioService;


        public override void Start()
        {
            base.Start();
            _audioService = ServiceLocator.Resolve<AudioService>();
        }
        
        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                if (IsBroken)
                {
                    _airNeedle.SetValue(_airNeedleBroken);
                }
                else
                {
                    PlayFX();
                    _airNeedle.SetValue(_airNeedleCorrect);
                }
            }
            else
            {
                _airNeedle.SetValue(0f);
            }
        }
        
        public void PlayFX()
        {
            _audioService.PlayFX(_airAlarmSFX);
        }
    }
}
