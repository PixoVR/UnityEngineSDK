using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class ThrottlePedalInteractable : PedalInteractable
    {
        [SerializeField] private ItemsEnum _throttlePushIn;
        [SerializeField] private ItemsEnum _throttlePariallyEngage;
        [SerializeField] private ItemsEnum _throttleReleased;

        public override void Awake()
        {
            base.Awake();
            _pedal.PedalPressed += PedalOnPedalPushIn;
            _pedal.PedalPartiallyEngaged += PedalOnPedalPartiallyEngaged;
            _pedal.PedalReleased += PedalOnPedalReleased;
        }

        private void PedalOnPedalPartiallyEngaged()
        {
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
