using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    public interface IStep
    {
        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem,StepFunction function, List<Interactable> interactables = null, Action onStepSkipped = null);

        public void FunctionFinished();
    }
}
