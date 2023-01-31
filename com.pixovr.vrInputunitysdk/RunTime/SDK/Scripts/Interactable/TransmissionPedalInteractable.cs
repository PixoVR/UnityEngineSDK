using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TransmissionPedalInteractable : PedalInteractable
    {
        [SerializeField] private ItemsEnum _transmissionPushIn;
        [SerializeField] private ItemsEnum _transmissionReleased;
        [SerializeField] private ItemsEnum _transmissionPartiallyEngage;
        [SerializeField] private string _sfxEngineRev;
        [SerializeField] private string _sfxEngineRev_PartiallyEngaged;

        public override void Awake()
        {
            base.Awake();
            _pedal.PedalPressed += PedalOnPedalPushIn;
            _pedal.PedalReleased += PedalOnPedalReleased;
            _pedal.PedalPartiallyEngaged += PedalOnPedalPartiallyEngage;
        }

        private void PedalOnPedalReleased()
        {
            // if (_keyInteractable.IsEngineWorking && (autoGearShifter.Drive || manualGearShifter.first)
            // {
            //     _audioService.PlayFX(_sfxEngineRev);
            // }
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _transmissionReleased
            });
        }

        private void PedalOnPedalPartiallyEngage()
        {
            if (_keyInteractable.IsEngineWorking)
               // && (autoGearShifter.Drive || manualGearShifter.first)
            {
                _audioService.PlayFX(_sfxEngineRev_PartiallyEngaged);
            }
            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _transmissionPartiallyEngage
            });
        }

        private void PedalOnPedalPushIn()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _transmissionPushIn
            });
        }
        

        public new void OnDestroy()
        {
            base.OnDestroy();
            _pedal.PedalPressed -= PedalOnPedalPushIn;
            _pedal.PedalPartiallyEngaged -= PedalOnPedalPartiallyEngage;
            _pedal.PedalReleased -= PedalOnPedalReleased;
        }
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _pedal.SetInteractionStatus(state);
        }
        
        public override void TurnOnOffState(bool turnOn)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(turnOn);
            }
        }
    }
}
