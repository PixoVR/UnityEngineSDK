using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PedalInteractable : InteractableClass
    {
        public Pedal _pedal;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private string _clipFX;
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _pedal.SetInteractionStatus(state);
        }

        public void Awake()
        {
            _pedal.PedalSelected += PedalOnPedalSelected;
        }

        public void OnDestroy()
        {
            _pedal.PedalSelected -= PedalOnPedalSelected;
        }

        private void PedalOnPedalSelected()
        {
            Execute();
            _audioService.PlayFX(_clipFX);
        }
    }
}
