using Autohand;
using DG.Tweening;
using PixoVR.Vrinput;
using System;
using UnityEngine;

public class GasPedal : Pedal
{
    public override void OnPedalPulled(Hand hand, Grabbable grabbable)
    {
        base.OnPedalPulled(hand, grabbable);

        _pedalActionPanel.Init("THROTTLE PEDAL", new PedalAction[3]
        {
            new PedalAction(){Name = "PUSH IN" , ActionState = ActionState.PUSH_IN},
            new PedalAction(){Name = "RELEASE" , ActionState = ActionState.RELEASE},
            new PedalAction(){Name = "PARTIALLY ENGAGE" , ActionState = ActionState.PARTIALLY_ENGAGE},
        });
    }
}
