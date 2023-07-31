using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    /// <summary>
    /// Interactive (true) method call and highlight on objects function (when a laser pointer is pointed at an object or a hand is close to it) 
    /// </summary>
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