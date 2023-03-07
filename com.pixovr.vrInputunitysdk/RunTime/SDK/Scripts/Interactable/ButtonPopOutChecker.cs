using System;
using System.Collections;
using _Project.Scripts.InteractableObjects.Buttons;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class ButtonPopOutChecker : InteractableClass
    {
        [SerializeField] private ButtonHandler _brakeButton;
        [SerializeField] private ButtonHandler _trailerSuplyButton;
        [SerializeField] private BrakePedal _breakPedal;
        [SerializeField] private ItemsEnum buttonPopOutCheckerBroken;
        [SerializeField] private ItemsEnum buttonPopOutCheckerCorrect;
        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;
        
        private StarterKeyInteractable _keyInteractable;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        private int _currentPSIValue = 60;

        private int _minPSIValue = 25;

        private int _pumpedDownPSIValue = 25;

        private int _pumpedUpPSIValue = 20;


        private void Start()
        {
            _keyInteractable = ServiceLocator.Resolve<StarterKeyInteractable>();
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
                _primaryAirNeedle.MaxAnimationTime = 1f;
                _secondaryAirNeedle.MaxAnimationTime = 1f;

                _breakPedal.PedalPumpedUp += OnBreakPedalPumpedUp;
                _breakPedal.PedalPumpedDown += OnBreakPedalPumpedDown;
                
                if (!IsBroken)
                {
                    _brakeButton.SetPressed(false);
                    _trailerSuplyButton.SetPressed(false);
                }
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
                _pumpedDownPSIValue = _pumpedUpPSIValue;

                if (!IsBroken && !_keyInteractable.IsEngineWorking)
                {
                    _brakeButton.SetPressed(false);
                    _trailerSuplyButton.SetPressed(false);
                }
            }

            _currentPSIValue -= _pumpedDownPSIValue;

            _primaryAirNeedle.SetValue(_currentPSIValue);
            _secondaryAirNeedle.SetValue(_currentPSIValue - SECONDARY_PSI_DIFFERENCE);
        }

        private void OnBreakPedalPumpedUp()
        {
            _currentPSIValue += _pumpedUpPSIValue;

            _primaryAirNeedle.SetValue(_currentPSIValue);
            _secondaryAirNeedle.SetValue(_currentPSIValue - SECONDARY_PSI_DIFFERENCE);
        }
    }
}