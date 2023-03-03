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
    public class ParkingBrakeInteractable : InteractableClass
    {
        [SerializeField] private ButtonHandler _button;
        [SerializeField] private HandTouchEvent _handTouchEvent;
        [SerializeField] private GameObject _statePanel;
        [SerializeField] private ItemsEnum _parkingBrakeIn;
        [SerializeField] private ItemsEnum _parkingBrakeOut;
        [SerializeField] private ItemsEnum _currentState;

        [SerializeField] private string _sfxButtonIN;
        [SerializeField] private string _sfxButtonOUT;
        
        [SerializeField] private string _escapingGas;

        private const float HAND_OVER_WAIT_TO_SUBMIT = 1.5f;
        
        private AudioService _audioService;
        private int _escapingGasFxId;
        private Coroutine _handOverCoroutine;
        public bool IsPressed => _button.IsPressed;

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
        
        private void OnButtonPressed(bool isPressed)
        {
            EventBetter.Raise(new ParkingBreaksValueChanged()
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
            Debug.Log($"HandTouchDisabled::ParkingBreak {state}");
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
                    EventBetter.Raise(new ParkingBreaksValueChanged()
                    {
                        IsOn = true
                    });
                    _button.SetPressed(true);
                }
                else
                {
                    EventBetter.Raise(new ParkingBreaksValueChanged()
                    {
                        IsOn = false
                    });
                    _button.SetPressed(false);
                }
            }
        }

        private void SelectedOUT()
        {
            _currentState = _parkingBrakeOut;
            
            EventBetter.Raise(new ParkingBreaksValueChanged()
            {
                IsOn = false
            });
            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeOut
            });
        }

        private void SelectedIN()
        {
            _currentState = _parkingBrakeIn;

            EventBetter.Raise(new ParkingBreaksValueChanged()
            {
                IsOn = true
            });
            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _parkingBrakeIn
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
