using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.Buttons;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Vrinput
{
    public class ButtonPopOutChecker : InteractableClass
    {
        [SerializeField] private ButtonHandler _brakeButton;
        [SerializeField] private ButtonHandler _trailerSuplyButton;
        [SerializeField] private ItemsEnum buttonPopOutCheckerBroken;
        [SerializeField] private ItemsEnum buttonPopOutCheckerCorrect;
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            StartCoroutine(TriggerEventOfStatus());
        }
        
        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                if (IsBroken)
                {
                    _brakeButton.SetPressed(true);
                    _trailerSuplyButton.SetPressed(true);
                }
                else
                {
                    _brakeButton.SetPressed(false);
                    _trailerSuplyButton.SetPressed(false);
                }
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
    }
}
