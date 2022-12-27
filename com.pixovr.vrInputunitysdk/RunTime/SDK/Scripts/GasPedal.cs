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

        _pedalActionPanel.ActionButtonClicked += OnActionButtonClicked;
    }

    private void OnActionButtonClicked(PedalAction pedalAction)
    {
        switch (pedalAction)
        {
            case PedalAction.PushIn:
                transform.DORotate(new Vector3(0,0,_pushInAngle),1);
                break;
            case PedalAction.Release:
                transform.DORotate(new Vector3(0, 0, 0), 1);
                break;
            case PedalAction.PartiallyEngage:
                transform.DORotate(new Vector3(0, 0, _pushInAngle / 2), 1);
                break;
            default:
                break;
        }
    }
}
