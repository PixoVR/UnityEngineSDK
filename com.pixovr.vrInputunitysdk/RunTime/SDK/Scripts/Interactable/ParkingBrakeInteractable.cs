using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using PixoVR.Vrinput.VrInput_Unity_Sdk.RunTime.SDK.Scripts.Buttons;
using UnityEngine;
using UnityEngine.UI;


namespace PixoVR.Vrinput
{
    public class ParkingBrakeInteractable : InteractableClass
    {
        [SerializeField] private ButtonHandler _button;
        [SerializeField] private AudioService _audioService;
        // [SerializeField] private GameObject _UI;
        // [SerializeField] private Button _buttonIN;
        // [SerializeField] private Button _buttonOUT;

        [SerializeField] private ItemsEnum _parkingBrakeIn;
        [SerializeField] private ItemsEnum _parkingBrakeOut;
        
        [SerializeField] private ItemsEnum _currentState;
        private void Awake()
        {
            _button.OnInteracted += InteractedWithButton;
            _button.OnPressed += SelectedINorOUT;
            // _boxCollider.GetComponent<BoxCollider>();
        }
        
        private void SelectedINorOUT(bool state)
        {
            if (state)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = ItemsEnum.PARKING_BRAKE_IN
                });
            }
            else
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = ItemsEnum.PARKING_BRAKE_OUT
                });
            }

        }

        private void SelectedOUT()
        {

            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeOut
            });
        }

        private void SelectedIN()
        {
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
