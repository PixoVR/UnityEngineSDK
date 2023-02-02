using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using _Project.Scripts.InteractableObjects.Buttons;
using UnityEngine;
using UnityEngine.UI;
using _Project.Scripts.InteractableObjects.Common;
using Autohand;

namespace PixoVR.Vrinput
{
    public class ParkingBrakeInteractable : InteractableClass
    {
        [SerializeField] private ButtonHandler _button;
        [SerializeField] private HandTouchEvent _handTouchEvent;
        [SerializeField] private ItemsEnum _parkingBrakeIn;
        [SerializeField] private ItemsEnum _parkingBrakeOut;
        [SerializeField] private ItemsEnum _currentState;
        [SerializeField] private int _airPSIAfterButtonPress = 90;

        [SerializeField] private string _sfxButtonIN;
        [SerializeField] private string _sfxButtonOUT;

        private AudioService _audioService;
        public bool IsPressed => _button.IsPressed;
        
        [SerializeField] private ObjectAxisRotator _airNeedle;

        private bool _airPSIChanged;

        public override void Awake()
        {
            base.Awake();
            _button.OnInteracted += InteractedWithButton;
            _button.OnRelease += SelectedINorOUT;
        }
        
        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        private void OnDestroy()
        {
            _button.OnInteracted -= InteractedWithButton;
            _button.OnRelease -= SelectedINorOUT;
        }
        
        private void SelectedINorOUT()
        {
            if (_button.IsPressed)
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
            SetGrabEnabled(state);
            _handTouchEvent.enabled = !state;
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
            _audioService.PlayFX(_sfxButtonOUT);
            _currentState = _parkingBrakeOut;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeOut
            });
        }

        private void SelectedIN()
        {
            _audioService.PlayFX(_sfxButtonIN);

            //TOOD Move to interactable
            if (!_airPSIChanged)
            {
                _airPSIChanged = true;

                _airNeedle.SetValue(_airPSIAfterButtonPress);
            }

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
        
    }
}
