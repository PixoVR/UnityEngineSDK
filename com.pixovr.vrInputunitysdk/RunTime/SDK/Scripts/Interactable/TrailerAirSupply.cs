using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class TrailerAirSupply : InteractableClass
    {
        [SerializeField] private PhysicsGadgetButton _button;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private GameObject _UI;
        [SerializeField] private Button _buttonIN;
        [SerializeField] private Button _buttonOUT;
        [SerializeField] private BoxCollider _boxCollider;
        
        
        [SerializeField] private ItemsEnum _currentState;


        private void Awake()
        {
            _button.OnPressed.AddListener(InteractedWithButton);
            _buttonIN.onClick.AddListener(SelectedIN);
            _buttonOUT.onClick.AddListener(SelectedOUT);
            _boxCollider.GetComponent<BoxCollider>();
        }
        
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _boxCollider.enabled = state;
        }

        private void SelectedOUT()
        {
            _buttonIN.interactable = true;
            _buttonOUT.interactable = false;
            _UI.SetActive(false);
            _currentState = ItemsEnum.TRAILER_AIR_SUPPLY_OUT;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemsEnum.TRAILER_AIR_SUPPLY_OUT
            });
        }

        private void SelectedIN()
        {
            _buttonIN.interactable = false;
            _buttonOUT.interactable = true;
            _UI.SetActive(false);
            _currentState = ItemsEnum.TRAILER_AIR_SUPPLY_IN;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemsEnum.TRAILER_AIR_SUPPLY_IN
            });
        }

        private void InteractedWithButton()
        {
            _UI.SetActive(true);
            if (_currentState == ItemsEnum.TRAILER_AIR_SUPPLY_OUT)
            {
                _buttonOUT.interactable = false;
                _buttonIN.interactable = true;
            }
            else
            {
                _buttonIN.interactable = false;
                _buttonOUT.interactable = true;
            }

            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
            _UI.SetActive(false);
        }

        private void OnDestroy()
        {
            _button.OnPressed.RemoveListener(InteractedWithButton);
            _buttonIN.onClick.RemoveListener(SelectedIN);
            _buttonOUT.onClick.RemoveListener(SelectedOUT);
        }
    }
}
