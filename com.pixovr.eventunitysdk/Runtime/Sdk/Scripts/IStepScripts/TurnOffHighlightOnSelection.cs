using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    public class TurnOffHighlightOnSelection : IStep
    {
        public event Action OnFunctionFinished;

        public void FunctionFinished()
        {

        }

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            foreach (var interactable in interactables)
            {
                interactable.TurnOffWaitForSelection();
            }

            OnFunctionFinished?.Invoke();
        }
    }
}