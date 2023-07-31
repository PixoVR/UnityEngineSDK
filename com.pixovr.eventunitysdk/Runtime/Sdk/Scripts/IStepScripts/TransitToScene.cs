using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class TransitToScene : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables, Action onStepSkipped = null)
        {
            Debug.Log("TransitToScene : IStep");
            
            interactables?[0].Execute();
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
