using System;
using System.Collections;
using _Project.Scripts.InteractableObjects.Buttons;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PixoVR.Vrinput
{
    public class ButtonPopOutChecker : InteractableClass
    {
        [SerializeField] private ButtonHandler _brakeButton;
        [SerializeField] private ButtonHandler _trailerSuplyButton;
        [SerializeField] private BrakePedal _breakPedal;
        [SerializeField] private ItemsEnum buttonPopOutCheckerBroken;
        [SerializeField] private ItemsEnum buttonPopOutCheckerCorrect;
        [SerializeField] private ItemsEnum _psi40ItemEvent;
        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;

        private StarterKeyInteractable _keyInteractable;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        private int _currentPSIValue;

        private int _initialPSIValue = 60;

        private int _minPSIValue = 25;

        private int _pumpedDownPSIValue = 30;

        private int _pumpedUpPSIValue = 20;

        private bool _alreadySendEvent;
        
        private void Start()
        {
            _keyInteractable = ServiceLocator.Resolve<StarterKeyInteractable>();
            
            _currentPSIValue = _initialPSIValue;
        }

        public override void Interactive(bool state)
        {
            base.Interactive(state);
            StartCoroutine(TriggerEventOfStatus());
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _minPSIValue = Random.Range(30, 40);
                _primaryAirNeedle.MaxAnimationTime = 1f;
                _secondaryAirNeedle.MaxAnimationTime = 1f;

                _breakPedal.PedalPumpedUp += OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown += OnBreakPedalPumpedDown;
            }
            else
            {
                _breakPedal.PedalPumpedUp -= OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown -= OnBreakPedalPumpedDown;
            }
        }

        public override void RepairElement()
        {
        }

        private IEnumerator TriggerEventOfStatus()
        {
            yield return new WaitForSeconds(0.1f);
            ButtonStatus();
        }

        private void ButtonStatus()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = IsBroken ? buttonPopOutCheckerBroken : buttonPopOutCheckerCorrect
            });
        }

        private void OnBreakPedalPumpedDown()
        {
            if (_currentPSIValue <= _minPSIValue)
            {
                if (!IsBroken)
                {
                    _brakeButton.SetPressed(false);
                    _trailerSuplyButton.SetPressed(false);
                }

                _pumpedDownPSIValue = _pumpedUpPSIValue;

                if (!IsBroken && !_keyInteractable.IsEngineWorking)
                {
                    _brakeButton.SetPressed(false);
                    _trailerSuplyButton.SetPressed(false);
                }

                if (!_alreadySendEvent)
                {
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = _psi40ItemEvent
                    });
                    
                    _alreadySendEvent = true;
                }
            }

            _currentPSIValue -= _pumpedDownPSIValue;

            _primaryAirNeedle.SetValue(_currentPSIValue);
            _secondaryAirNeedle.SetValue(_currentPSIValue - SECONDARY_PSI_DIFFERENCE);
        }

        private void OnBreakPedalPumpedUp()
        {
            if(_currentPSIValue == _initialPSIValue) return;
            
            _currentPSIValue += _pumpedUpPSIValue;

            _primaryAirNeedle.SetValue(_currentPSIValue);
            _secondaryAirNeedle.SetValue(_currentPSIValue - SECONDARY_PSI_DIFFERENCE);
        }
    }
}