using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Event
{
    public class OpenInformationMenuAboutItem : IStep
    {

        public event Action OnStepFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            interactables?[0].Execute();
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnStepFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.OpenInformationMenuAboutItem
            // });
        }
    }
}
