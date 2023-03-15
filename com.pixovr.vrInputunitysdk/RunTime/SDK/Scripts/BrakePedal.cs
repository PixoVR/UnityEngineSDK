using System;
using Autohand;
using DG.Tweening;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class BrakePedal : Pedal
    {
        [Tooltip("Trigger for pause pumping when air 60 PSI")]
        [SerializeField] private ItemsEnum _psi60ItemEvent;
        [Tooltip("Trigger for pause pumping when air 40 PSI")]
        [SerializeField] private ItemsEnum _psi40ItemEvent;
        [SerializeField] private ItemsEnum _trigerForContinuePumping;

        protected override void Awake()
        {
            base.Awake();
            EventBetter.Listen(this, (TriggeredItemEvent msg) => StopPumping(msg.item));
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            EventBetter.Unlisten<TriggeredItemEvent>(this);
        }
        
        private void StopPumping(ItemsEnum triggeredItem)
        {
            if(CurrentPedalState != PedalState.PUMP) return;

            if (triggeredItem == _psi40ItemEvent ||
                triggeredItem == _psi60ItemEvent )
            {
                _sequence.Pause();
            }
            else if (triggeredItem == _trigerForContinuePumping)
            {
                _sequence.Play();
            }
        }

        public override void OnPedalPulled(Hand hand, Grabbable grabbable)
        {
            base.OnPedalPulled(hand, grabbable);

            _pedalActionPanel.Init("BRAKE PEDAL", new PedalStates[3]
            {
                new PedalStates(){Name = "PRESS" , PedalState = PedalState.PUSH_IN},
                new PedalStates(){Name = "RELEASE" , PedalState = PedalState.RELEASE},
                new PedalStates(){Name = "PUMP" , PedalState = PedalState.PUMP},
            },
                CurrentPedalState);
        }
    }
}