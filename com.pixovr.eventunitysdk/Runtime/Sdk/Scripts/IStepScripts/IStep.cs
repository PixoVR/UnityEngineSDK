using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    /// <summary>
    /// Basic interface of functions. (Please note that iStep is a wrong name)
    /// </summary>
    public interface IStep
    {
        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null);
        
        /// <summary>
        /// Called to end current step and start a next one.
        /// </summary>
        public void FunctionFinished();
    }
}
