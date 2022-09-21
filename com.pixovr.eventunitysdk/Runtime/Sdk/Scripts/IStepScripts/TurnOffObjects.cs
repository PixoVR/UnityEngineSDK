using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class TurnOffObjects : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables)
        {
            foreach (var item in interactables)
            {
                item.TurnOnOffState(false);
            }
        }
    }
}