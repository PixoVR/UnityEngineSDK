using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;


namespace PixoVR.Vrinput
{
    public class ParkingBrakeInteractable : InteractableClass
    {
        [SerializeField] private PhysicsGadgetButton _button;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private GameObject _UI;
        [SerializeField] private Button _buttonIN;
        [SerializeField] private Button _buttonOUT;

        [SerializeField] private ItemsEnum _parkingBrakeIn;
        [SerializeField] private ItemsEnum _parkingBrakeOut;
        
        [SerializeField] private ItemsEnum _currentState;
        private void Awake()
        {
            _button.OnPressed.AddListener(InteractedWithButton);
            _buttonIN.onClick.AddListener(SelectedIN);
            _buttonOUT.onClick.AddListener(SelectedOUT);
        }

        private void SelectedOUT()
        {
            _buttonIN.interactable = true;
            _buttonOUT.interactable = false;
            _UI.SetActive(false);
            _currentState = _parkingBrakeOut;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeOut
            });
        }

        private void SelectedIN()
        {
            _buttonIN.interactable = false;
            _buttonOUT.interactable = true;
            _UI.SetActive(false);
            _currentState = _parkingBrakeIn;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeIn
            });
        }

        private void InteractedWithButton()
        {
            _UI.SetActive(true);
            if (_currentState == _parkingBrakeOut)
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
