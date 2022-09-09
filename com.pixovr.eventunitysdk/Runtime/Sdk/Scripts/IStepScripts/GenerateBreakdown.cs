using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PicoVR.Event
{
    public class GenerateBreakdown : IStep
    {
        public event Action OnStepFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            foreach (var item in interactables)
            {
                item.GeneratBreakdown();
            }
        }
    }
}
