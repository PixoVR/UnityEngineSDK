using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Function of cyclically launching the method after some time specified in the steplist
    /// </summary>
    public class SetTimer : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null,
            Action onStepSkipped = null)
        {
            if (interactables == null) return;
            
            foreach (var interactable in interactables)
            {
                if (string.IsNullOrEmpty(function.value))
                {
                    Debug.LogError("seconds value is empty");

                    return;
                }

                var seconds = float.Parse(function.value, System.Globalization.CultureInfo.InvariantCulture);
                
                interactable.SetTimer(seconds);
            }
            
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}