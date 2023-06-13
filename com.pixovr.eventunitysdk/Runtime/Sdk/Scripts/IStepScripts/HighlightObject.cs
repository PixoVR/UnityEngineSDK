using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Highlight on objects function
    /// </summary>
    public class HighlightObject : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(
            StepItem stepItem,
            StepFunction function,
            List<InteractableClass> interactables,
            Action onStepSkipped = null
        )
        {
            Debug.Log("HighlightObject : IStep");

            foreach (var item in interactables)
            {
                item.Highlight(true);
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}