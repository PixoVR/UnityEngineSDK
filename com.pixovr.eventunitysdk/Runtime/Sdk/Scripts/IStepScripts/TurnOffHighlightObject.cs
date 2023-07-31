using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// TurnOnOFF (false) method call and highlight off on interactable objects function 
    /// </summary>
    public class TurnOffHighlightObject : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            Debug.Log("TurnOffHighlightObject : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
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