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
    public class TrailerAirSupply : InteractableClass
    {
        [SerializeField] private ButtonHandler _button;
        [SerializeField] private HandTouchEvent _handTouchEvent;
        [SerializeField] private ItemsEnum _airSupplyIn;
        [SerializeField] private ItemsEnum _airSupplyOut;
        [SerializeField] private ItemsEnum _currentState;

        [SerializeField] private string _sfxButtonIN;
        [SerializeField] private string _sfxButtonOUT;
        [SerializeField] private int _airPSIAfterButtonPress = 110;

        private AudioService _audioService;

        [SerializeField] private ObjectAxisRotator _airNeedle;

        private bool _isAirPSIChanged;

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

        private void SelectedOUT()
        {
            _audioService.PlayFX(_sfxButtonOUT);
            _currentState = _airSupplyOut;

            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _airSupplyOut
            });
        }

        private void SelectedIN()
        {
            _audioService.PlayFX(_sfxButtonIN);
            _currentState = _airSupplyIn;

            //TODO move to separate interactable
            if (!_isAirPSIChanged)
            {
                _isAirPSIChanged = true;

                _airNeedle.SetValue(_airPSIAfterButtonPress);
            }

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
