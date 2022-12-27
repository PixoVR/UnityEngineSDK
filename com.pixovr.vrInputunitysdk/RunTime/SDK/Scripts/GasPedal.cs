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
            PedalAction.PushIn,
            PedalAction.Release, 
            PedalAction.PartiallyEngage 
        });
    }
}
