using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class ThrottlePedalInteractable : PedalInteractable
    {
        [SerializeField] private StarterKey _keySwitch; 
        [SerializeField] private ItemsEnum _throttlePushIn;
        [SerializeField] private ItemsEnum _throttlePariallyEngage;
        [SerializeField] private ItemsEnum _throttleReleased;
        [SerializeField] private string _sfxEngineRev;
        [SerializeField] private string _sfxEngineRev_PartiallyEngaged;

        private void Awake()
        {
            base.Awake();
            _pedal.PedalPressed += PedalOnPedalPushIn;
            _pedal.PedalPartiallyEngaged += PedalOnPedalPartiallyEngaged;
            _pedal.PedalReleased += PedalOnPedalReleased;
        }

        private void PedalOnPedalPartiallyEngaged()
        {
            if (_keyInteractable.IsEngineWorking)
            {
                _audioService.PlayFX(_sfxEngineRev_PartiallyEngaged);
            }
            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _throttlePariallyEngage
            });
        }

        private void PedalOnPedalReleased()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _throttleReleased
            });
        }

        private void PedalOnPedalPushIn()
        {
            if (_keyInteractable.IsEngineWorking)
            {
                _audioService.PlayFX(_sfxEngineRev);
            }

            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _throttlePushIn
            });
        }
        

        public void OnDestroy()
        {
            base.OnDestroy();
            _pedal.PedalPressed -= PedalOnPedalPushIn;
            _pedal.PedalPartiallyEngaged -= PedalOnPedalPartiallyEngaged;
            _pedal.PedalReleased -= PedalOnPedalReleased;
        }
    }
}
