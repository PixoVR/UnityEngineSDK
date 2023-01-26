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
        [SerializeField] private ObjectAxisRotator _airNeedle;

        private int _currentPSIValue = 90;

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
                _airNeedle.MaxAnimationTime = 1f;

                if (IsBroken)
                {
                    _brakeButton.SetPressed(true);
                    _trailerSuplyButton.SetPressed(true);
                }
                else
                {
                    _breakPedal.PedalPumpedUp += OnBreakPedalPumpedUp;
                    _breakPedal.PedalPumpedDown += OnBreakPedalPumpedDown;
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

                _brakeButton.SetPressed(false);
                _trailerSuplyButton.SetPressed(false);
            }

            _currentPSIValue -= _pumpedDownPSIValue;

            _airNeedle.SetValue(_currentPSIValue);
        }

        private void OnBreakPedalPumpedUp()
        {
            _currentPSIValue += _pumpedUpPSIValue;

            _airNeedle.SetValue(_currentPSIValue);
        }

    }
}
