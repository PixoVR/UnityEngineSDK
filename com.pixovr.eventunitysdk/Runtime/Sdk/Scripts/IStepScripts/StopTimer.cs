using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Stop function of cyclically launching the method after some time specified in the steplist
    /// </summary>
    public class StopTimer : IStep
    {
        public event Action OnFunctionFinished;
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            if(interactables == null) return;

            foreach (var interactable in interactables)
            {
                interactable.StopTimer();
            }
            
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
