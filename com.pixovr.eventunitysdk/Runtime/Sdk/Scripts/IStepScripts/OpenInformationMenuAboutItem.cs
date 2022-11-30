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

        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            interactables?[0].Execute();
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.OpenInformationMenuAboutItem
            // });
        }
    }
}
