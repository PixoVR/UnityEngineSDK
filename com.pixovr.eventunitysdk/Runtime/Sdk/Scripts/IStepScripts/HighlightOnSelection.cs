using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class HighlightOnSelection : IStep
    {
        public event Action OnFunctionFinished;

        public void FunctionFinished()
        {

        }

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            foreach (var interactable in interactables)
            {
                interactable.WaitForSelection();
            }

            OnFunctionFinished?.Invoke();
        }
    }
}
