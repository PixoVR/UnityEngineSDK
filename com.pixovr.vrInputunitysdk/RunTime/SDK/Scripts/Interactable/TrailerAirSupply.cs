using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using PixoVR.Vrinput.VrInput_Unity_Sdk.RunTime.SDK.Scripts.Buttons;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class TrailerAirSupply : InteractableClass
    {
        [SerializeField] private ButtonHandler _button;
        [SerializeField] private AudioService _audioService;
        // [SerializeField] private GameObject _UI;
        // [SerializeField] private Button _buttonIN;
        // [SerializeField] private Button _buttonOUT;
        [SerializeField] private BoxCollider _boxCollider;
        
        
        [SerializeField] private ItemsEnum _currentState;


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
            // _button.OnPressed.RemoveListener(InteractedWithButton);
            // _buttonIN.onClick.RemoveListener(SelectedIN);
            // _buttonOUT.onClick.RemoveListener(SelectedOUT);
        }
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _boxCollider.enabled = state;
        }

        private void SelectedINorOUT(bool state)
        {
            if (state)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = ItemsEnum.TRAILER_AIR_SUPPLY_IN
                });
            }
            else
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = ItemsEnum.TRAILER_AIR_SUPPLY_OUT
                });
            }

        }

        private void SelectedOUT()
        {
            // _buttonIN.interactable = true;
            // _buttonOUT.interactable = false;
            // _UI.SetActive(false);
            _currentState = ItemsEnum.TRAILER_AIR_SUPPLY_OUT;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemsEnum.TRAILER_AIR_SUPPLY_OUT
            });
        }

        private void SelectedIN()
        {
            // _buttonIN.interactable = false;
            // _buttonOUT.interactable = true;
            // _UI.SetActive(false);
            // _currentState = ItemsEnum.TRAILER_AIR_SUPPLY_IN;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemsEnum.TRAILER_AIR_SUPPLY_IN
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
            // _UI.SetActive(false);
        }

    }
}
