using Autohand;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TransmisionPedal : Pedal
    {
        public override void OnPedalPulled(Hand hand, Grabbable grabbable)
        {
            base.OnPedalPulled(hand, grabbable);

            _pedalActionPanel.Init("TRANSMISION PEDAL", new PedalAction[3]
            {
            PedalAction.PUSH_IN,
            PedalAction.RELEASE,
            PedalAction.PARTIALLY_ENGAGE
            });           
        }
    }
}
