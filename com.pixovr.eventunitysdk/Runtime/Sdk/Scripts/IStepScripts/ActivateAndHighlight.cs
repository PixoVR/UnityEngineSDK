using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class ActivateAndHighlight : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("ActivateAndHighlight : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Interactive(true);
                    item.Highlight(true);
                }
            }

            FunctionFinished();
        }
        
        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.ActivateAndHighlight
            // });
        }
    }
}