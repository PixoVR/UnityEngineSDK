using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    public class HideModel : IStep
    {

        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            interactables?[0].HideModel();
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
