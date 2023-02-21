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

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        private int _currentPSIValue = 90;
        
        private int _lowAirIndicationPSI = 60;

        private int _minPSIValue = 25;

        private int _pumpedDownPSIValue = 25;

        private int _pumpedUpPSIValue = 20;


        public override void Interactive(bool state)
        {
            base.Interactive(state);
            StartCoroutine(TriggerEventOfStatus());
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                EventBetter.Raise(new AirBreakIndicationStateChange() { IsOn = false });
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

                if (!IsBroken)
                {
                    _brakeButton.SetPressed(false);
                    _trailerSuplyButton.SetPressed(false);
                }
            }

            if (_currentPSIValue <= _lowAirIndicationPSI)
            {
                EventBetter.Raise(new AirBreakIndicationStateChange() { IsOn = true });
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