using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Event
{
    public class OpenInteractionMenuForItem : IStep
    {

        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            interactables?[0].OpenInteractionMenu();
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
