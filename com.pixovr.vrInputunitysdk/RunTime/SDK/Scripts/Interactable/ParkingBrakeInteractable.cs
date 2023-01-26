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
    public class ParkingBrakeInteractable : InteractableClass
    {
        private const int AIR_PSI_AFTER_BUTTON_PRESSING = 90;

        [SerializeField] private ButtonHandler _button;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private BoxCollider _boxCollider;

        [SerializeField] private ItemsEnum _parkingBrakeIn;
        [SerializeField] private ItemsEnum _parkingBrakeOut;
        
        [SerializeField] private ItemsEnum _currentState;

        [SerializeField] private ObjectAxisRotator _airNeedle;

        private void Awake()
        {
            _button.OnInteracted += InteractedWithButton;
            _button.OnPressed += SelectedINorOUT;
            _boxCollider.GetComponent<BoxCollider>();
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
        }

        private void SelectedOUT()
        {
            _currentState = _parkingBrakeOut;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeOut
            });
        }

        private void SelectedIN()
        {
            _airNeedle.SetValue(AIR_PSI_AFTER_BUTTON_PRESSING);

            _currentState = _parkingBrakeIn;

            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeIn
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

        private void OnDestroy()
        {
            _button.OnInteracted -= InteractedWithButton;
            _button.OnPressed -= SelectedINorOUT;
        }
    }
}
