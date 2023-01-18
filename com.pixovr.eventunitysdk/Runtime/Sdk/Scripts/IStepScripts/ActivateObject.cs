using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class ActivateObject : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables, Action onStepSkipped = null)
        {
            Debug.Log("ActivateObject : IStep");
            foreach (var item in interactables)
            {
                item.Interactive(true);
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}