using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    public class HideModel : IStep
    {

        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.HideModel();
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
