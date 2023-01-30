using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    public class ActivateAndHighlightOnSelection : IStep
    {
        public event Action OnFunctionFinished;

        public void FunctionFinished()
        {

        }

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            if (interactables != null)
            {
                foreach (var interactable in interactables)
                {
                    interactable.Interactive(true);
                    interactable.WaitForSelection();
                }
            }

            OnFunctionFinished?.Invoke();
        }
    }
}