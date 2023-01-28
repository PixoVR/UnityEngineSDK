using Autohand;

namespace PixoVR.Vrinput
{
    public class BrakePedal : Pedal
    {
        public override void OnPedalPulled(Hand hand, Grabbable grabbable)
        {
            base.OnPedalPulled(hand, grabbable);

            _pedalActionPanel.Init("BRAKE PEDAL", new PedalStates[3]
            {
                new PedalStates(){Name = "PUSH IN" , PedalState = PedalState.PUSH_IN},
                new PedalStates(){Name = "RELEASE" , PedalState = PedalState.RELEASE},
                new PedalStates(){Name = "PUMP" , PedalState = PedalState.PUMP},
            },
                CurrentPedalState);
        }
    }
}