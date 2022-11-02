using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class DeactivateAndHighlightOff : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("DeactivateAndHighlightOff : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Interactive(false);
                    item.Highlight(false);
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
            //     TypeOfFunction = Function.DeactivateAndHighlightOff
            // });
        }
    }
}