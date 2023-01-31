using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class BrakePedalInteractable : PedalInteractable
    {
        [SerializeField] private ItemsEnum _brakePushIn;
        [SerializeField] private ItemsEnum _brakePumped;
        [SerializeField] private ItemsEnum _brakeReleased;
        
        public override void Awake()
        {
            base.Awake();
            _pedal.PedalPressed += PedalOnPedalPushIn;
            _pedal.PedalPumped += PedalOnPedalPumped;
            _pedal.PedalReleased += PedalOnPedalReleased;
        }

        private void PedalOnPedalReleased()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _brakeReleased
            });
        }

        private void PedalOnPedalPumped()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _brakePumped
            });
        }

        private void PedalOnPedalPushIn()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _brakePushIn
            });
        }
        

        public new void OnDestroy()
        {
            base.OnDestroy();
            _pedal.PedalPressed -= PedalOnPedalPushIn;
            _pedal.PedalPumped -= PedalOnPedalPumped;
            _pedal.PedalReleased -= PedalOnPedalReleased;
        }

    }
}
