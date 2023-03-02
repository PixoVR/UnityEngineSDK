using System;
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
        [SerializeField] private GameObject _statePanel;
        [SerializeField] private ItemsEnum _airSupplyIn;
        [SerializeField] private ItemsEnum _airSupplyOut;
        [SerializeField] private ItemsEnum _currentState;

        [SerializeField] private string _sfxButtonIN;
        [SerializeField] private string _sfxButtonOUT;

        private AudioService _audioService;
        
        private bool _isAirPSIChanged;

        public override void Awake()
        {
            base.Awake();
            _button.OnInteracted += InteractedWithButton;
            _button.OnRelease += SelectedINorOUT;
            _button.OnPressed += OnButtonPressed;
            _handTouchEvent.HandStartTouch.AddListener(OnTouchBegin);
            _handTouchEvent.HandStopTouch.AddListener(OnTouchEnd);
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        private void OnDestroy()
        {
            _button.OnInteracted -= InteractedWithButton;
            _button.OnRelease -= SelectedINorOUT;
            _button.OnPressed -= OnButtonPressed;
            _handTouchEvent.HandStartTouch.RemoveListener(OnTouchBegin);
            _handTouchEvent.HandStopTouch.RemoveListener(OnTouchEnd);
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
                    EventBetter.Raise(new AirSupplyButtonStateChanged()
                    {
                        IsOn = true
                    });
                    _button.SetPressed(true);
                }
                else
                {
                    EventBetter.Raise(new AirSupplyButtonStateChanged()
                    {
                        IsOn = false
                    });
                    _button.SetPressed(false);
                }
            }
        }

        private void OnTouchBegin(Hand hand)
        {
            _statePanel.SetActive(true);
        }

        private void OnTouchEnd(Hand hand)
        {
            _statePanel.SetActive(false);
        }

        private void OnButtonPressed(bool isPressed)
        {
            EventBetter.Raise(new AirSupplyButtonStateChanged()
            {
                IsOn = isPressed
            });
            
            _audioService.PlayFX(isPressed ? _sfxButtonIN : _sfxButtonOUT);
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
            _currentState = _airSupplyOut;

            EventBetter.Raise(new AirSupplyButtonStateChanged()
            {
                IsOn = false
            });
            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _airSupplyOut
            });
        }

        private void SelectedIN()
        {
            _currentState = _airSupplyIn;

            EventBetter.Raise(new AirSupplyButtonStateChanged()
            {
                IsOn = true
            });
            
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
