using Autohand;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class BrakePedal : Pedal
    {
        public override void OnPedalPulled(Hand hand, Grabbable grabbable)
        {
            base.OnPedalPulled(hand, grabbable);

            _pedalActionPanel.Init("THROTTLE PEDAL", new PedalAction[3]
            {
            PedalAction.PushIn,
            PedalAction.Release,
            PedalAction.PUMP
            });

            _pedalActionPanel.ActionButtonClicked += OnActionButtonClicked;
        }

        private void OnActionButtonClicked(PedalAction pedalAction)
        {
            switch (pedalAction)
            {
                case PedalAction.PushIn:
                    break;
                case PedalAction.Release:
                    break;
                case PedalAction.PUMP:
                    break;
                default:
                    break;
            }
        }
    }
}
