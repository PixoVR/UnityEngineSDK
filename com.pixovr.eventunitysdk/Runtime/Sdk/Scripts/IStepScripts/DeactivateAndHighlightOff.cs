using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Interactive (false) method call and highlight off interactable objects function 
    /// </summary>
    public class DeactivateAndHighlightOff : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            Debug.Log("DeactivateAndHighlightOff : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Interactive(false);
                    item.Highlight(false);
                    item.TurnOffWaitForSelection();
                }
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}