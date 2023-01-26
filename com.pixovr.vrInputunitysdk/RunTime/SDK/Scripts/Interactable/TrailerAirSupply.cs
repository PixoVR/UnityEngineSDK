using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using _Project.Scripts.InteractableObjects.Buttons;
using UnityEngine;
using UnityEngine.UI;
using _Project.Scripts.InteractableObjects.Common;

namespace PixoVR.Vrinput
{
    public class TrailerAirSupply : InteractableClass
    {
        private const int AIR_PSI_AFTER_BUTTON_PRESSING = 110;

        [SerializeField] private ButtonHandler _button;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private BoxCollider _boxCollider;
        
        [SerializeField] private ItemsEnum _airSupplyIn;
        [SerializeField] private ItemsEnum _airSupplyOut;
        
        [SerializeField] private ItemsEnum _currentState;

        [SerializeField] private ObjectAxisRotator _airNeedle;

        private void Awake()
        {
            _button.OnInteracted += InteractedWithButton;
            _button.OnPressed += SelectedINorOUT;

            _boxCollider.GetComponent<BoxCollider>();
        }
        
        private void OnDestroy()
        {
            _button.OnInteracted -= InteractedWithButton;
            _button.OnPressed -= SelectedINorOUT;
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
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
            }
            else
            {
                SelectedOUT();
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

            _airNeedle.SetValue(AIR_PSI_AFTER_BUTTON_PRESSING);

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
    }
}
