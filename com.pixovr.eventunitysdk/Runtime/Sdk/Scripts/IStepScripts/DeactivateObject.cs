using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class DeactivateObject : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("DeactivateObject : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Interactive(false);
                }
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnStepFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.DeactivateObject
            // });
        }
    }
}