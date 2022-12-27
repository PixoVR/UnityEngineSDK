using Autohand;
using DG.Tweening;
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

            _pedalActionPanel.Init("BRAKE PEDAL", new PedalAction[3]
            {
                new PedalAction(){Name = "PUSH IN" , ActionState = ActionState.PUSH_IN},
                new PedalAction(){Name = "RELEASE" , ActionState = ActionState.RELEASE},
                new PedalAction(){Name = "PUMP" , ActionState = ActionState.PUMP},
            });
        }
    }
}