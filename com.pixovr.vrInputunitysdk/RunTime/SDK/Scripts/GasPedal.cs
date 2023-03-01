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

        _pedalActionPanel.Init("ACCELERATOR PEDAL", new PedalStates[3]
        {
            new PedalStates(){Name = "PRESS" , PedalState = PedalState.PUSH_IN},
            new PedalStates(){Name = "RELEASE" , PedalState = PedalState.RELEASE},
            new PedalStates(){Name = "PARTIALLY ENGAGE" , PedalState = PedalState.PARTIALLY_ENGAGE},
        },
            CurrentPedalState);
    }
}
