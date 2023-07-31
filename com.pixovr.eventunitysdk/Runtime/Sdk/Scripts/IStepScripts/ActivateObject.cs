using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Interactive (true) method call on interactable objects function
    /// Often this is used to enable the ability to grob an object or turn it on with a pointer
    /// </summary>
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