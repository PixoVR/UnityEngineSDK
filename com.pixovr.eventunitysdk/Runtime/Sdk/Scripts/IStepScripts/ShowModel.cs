using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    /// <summary>
    /// Show model method call
    /// </summary>
    public class ShowModel : IStep
    {

        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            interactables?[0].ShowModel();
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
