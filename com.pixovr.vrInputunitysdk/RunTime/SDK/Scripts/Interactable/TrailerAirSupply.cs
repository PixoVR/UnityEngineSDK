using System;
using System.Collections;
using System.Collections.Generic;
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
        [SerializeField] private string _escapingGas;
        
        private AudioService _audioService;

        private const float HAND_OVER_WAIT_TO_SUBMIT = 1.5f;
        
        private Coroutine _handOverCoroutine;
        private bool _isAirPSIChanged;
        private int _escapingGasFxId;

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
            StopHandOverCoroutine();
            _button.OnInteracted -= InteractedWithButton;
            _button.OnRelease -= SelectedINorOUT;
            _button.OnPressed -= OnButtonPressed;
            _handTouchEvent.HandStartTouch.RemoveListener(OnTouchBegin);
            _handTouchEvent.HandStopTouch.RemoveListener(OnTouchEnd);
        }

        private void StopHandOverCoroutine()
        {
            if (_handOverCoroutine != null)
            {
                StopCoroutine(_handOverCoroutine);
            }
        }

        public override void Interactive(bool state)
        {
            Debug.Log($"HandTouchDisabled::AirSupply {state}");
            base.Interactive(state);
            SetGrabEnabled(state);
            if (!state)
            {
                StopHandOverCoroutine();
            }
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
            if (IsActive)
            {
                StopHandOverCoroutine();
                _handOverCoroutine = StartCoroutine(HandOverTimer());
            }
            _statePanel.SetActive(true);
        }

        private void OnTouchEnd(Hand hand)
        {
            if (IsActive)
            {
                StopHandOverCoroutine();
            }

            _statePanel.SetActive(false);
        }

        private IEnumerator HandOverTimer()
        {
            yield return new WaitForSeconds(HAND_OVER_WAIT_TO_SUBMIT);
            
            SelectedINorOUT();
        }

        private void OnButtonPressed(bool isPressed)
        {
            EventBetter.Raise(new AirSupplyButtonStateChanged()
            {
                IsOn = isPressed
            });

            if (isPressed)
            {
                _audioService.PlayFX(_sfxButtonIN);
                
                _escapingGasFxId = _audioService.PlayFX(_escapingGas);
            }

            else
            {
                _audioService.PlayFX(_sfxButtonOUT);
                
                _audioService.StopFxById(_escapingGasFxId);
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
            StopHandOverCoroutine();
            // EventBetter.Raise(new TriggeredItemEvent()
            // {
            //     item = ItemId
            // });
        }
    }
}
