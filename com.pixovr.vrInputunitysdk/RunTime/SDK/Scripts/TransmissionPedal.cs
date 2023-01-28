using Autohand;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TransmissionPedal : Pedal
    {
        public override void OnPedalPulled(Hand hand, Grabbable grabbable)
        {
            base.OnPedalPulled(hand, grabbable);

            _pedalActionPanel.Init("TRANSMISSION PEDAL", new PedalStates[3]
            {
                new PedalStates(){Name = "PUSH IN" , PedalState = PedalState.PUSH_IN},
                new PedalStates(){Name = "RELEASE" , PedalState = PedalState.RELEASE},
                new PedalStates(){Name = "PARTIALLY ENGAGE" , PedalState = PedalState.PARTIALLY_ENGAGE},
            },
                CurrentPedalState);
        }
    }
}