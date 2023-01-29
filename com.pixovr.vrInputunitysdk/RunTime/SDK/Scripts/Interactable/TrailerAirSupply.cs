using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using _Project.Scripts.InteractableObjects.Buttons;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class TrailerAirSupply : InteractableClass
    {
        [SerializeField] private ButtonHandler _button;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private BoxCollider _boxCollider;
        
        [SerializeField] private ItemsEnum _airSupplyIn;
        [SerializeField] private ItemsEnum _airSupplyOut;
        
        [SerializeField] private ItemsEnum _currentState;


        public override void Awake()
        {
            base.Awake();
            _button.OnInteracted += InteractedWithButton;
            _button.OnPressed += SelectedINorOUT;
            _boxCollider.GetComponent<BoxCollider>();
        }
        
        private void OnDestroy()
        {
            _button.OnInteracted -= InteractedWithButton;
            _button.OnPressed -= SelectedINorOUT;
        }
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _boxCollider.enabled = state;
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                if (IsBroken)
                {
                    _button.SetPressed(true);
                }
                else
                {
                    _button.SetPressed(false);
                }
            }
            else
            {
                
            }
        }
        
        private void SelectedINorOUT(bool state)
        {
            if (state)
            {
                SelectedIN();
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = _airSupplyIn
                });
            }
            else
            {
                SelectedOUT();
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = _airSupplyOut
                });
            }

        }

        private void SelectedOUT()
        {
            _currentState = _airSupplyOut;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _airSupplyOut
            });
        }

        private void SelectedIN()
        {
            _currentState = _airSupplyIn;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _airSupplyIn
            });
        }

        private void InteractedWithButton()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

    }
}
