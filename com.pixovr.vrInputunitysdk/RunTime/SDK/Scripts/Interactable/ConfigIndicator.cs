using System;
using PixoVR.Event;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Vrinput
{
    [RequireComponent(typeof(ConfigurableSteps))]
    public class ConfigIndicator : InteractableClass
    {
        private ConfigurableSteps gadgetlever;
        private Rigidbody rig;

        public override void Awake()
        {
            base.Awake();
            gadgetlever = GetComponent<ConfigurableSteps>();
            rig = GetComponent<Rigidbody>();
        }

        public void OnPressed()
        {
            if (IsActive)
            {
                if (StepsId.Length > 0)
                {
                    OnClickGrab(StepsId[0]);
                }
            }
        }

        public void OnEnable()
        {
            gadgetlever.StepEvents = new Action[StepsId.Length];
            for (int i = 0; i < StepsId.Length; i++)
            {
                int j = i;
                gadgetlever.StepEvents[j] += () => { OnClickGrab(StepsId[j]); };
            }
        }
        

        public override void Interactive(bool state)
        {
            IsActive = state;
            rig.isKinematic = !state;
        }

        private void OnClickGrab(ItemsEnum itemId)
        {
            if (itemId >= 0)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = itemId
                });
            }
        }
    }
}