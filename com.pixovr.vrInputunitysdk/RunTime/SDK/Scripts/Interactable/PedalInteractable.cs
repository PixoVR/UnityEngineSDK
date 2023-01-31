using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PedalInteractable : InteractableClass
    {
        protected AudioService _audioService;
        protected StarterKeyInteractable _keyInteractable;
        public Pedal _pedal;
        [SerializeField] private string _clipFX;
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _pedal.SetInteractionStatus(state);
        }

        public override void Awake()
        {
            base.Awake();
            _pedal.PedalSelected += PedalOnPedalSelected;
        }

        public override void TurnOnOffState(bool turnOn)
        {
            if(!turnOn)
                _pedal.Release();
        }

        public override void Start()
        {
            base.Start();
            _keyInteractable = ServiceLocator.Resolve<StarterKeyInteractable>();
            _audioService = ServiceLocator.Resolve<AudioService>();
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
