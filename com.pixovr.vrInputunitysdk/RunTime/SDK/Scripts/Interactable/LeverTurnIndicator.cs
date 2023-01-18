using Autohand;
using PixoVR.Event;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class LeverTurnIndicator : InteractableClass
    {
        [SerializeField]
        private PhysicsGadgetLever gadgetlever;
        [SerializeField]
        private Rigidbody rig;
        
        public void OnEnable()
        {
            for (int i = 0; i < gadgetlever.stepEvents.Length; i++)
            {
                int j = i + 1;
                gadgetlever.stepEvents[j - 1].OnStepEnter.AddListener(() => OnClickGrab(j));
            }
        }

        public override void Interactive(bool state)
        {
            rig.isKinematic = !state;
        }
        private void OnClickGrab(int step)
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = StepsId[step - 1]
            });
            ;
        }
    }
}