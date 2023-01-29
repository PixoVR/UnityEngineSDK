using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class ActivateAndHighlight : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(
            StepItem stepItem,
            StepFunction function,
            List<InteractableClass> interactables,
            Action onStepSkipped = null
        )
        {
            Debug.Log("ActivateAndHighlight : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Interactive(true);

                    item.Highlight(true);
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