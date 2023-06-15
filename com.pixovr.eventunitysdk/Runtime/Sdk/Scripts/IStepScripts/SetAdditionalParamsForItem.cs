using System;
using System.Collections.Generic;

namespace PixoVR.Event
{
    public class SetAdditionalParamsForItem : IStep
    {

        public event Action OnFunctionFinished;
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            interactables?[0].SetParametersForItem(function.value, function.additionalValues);
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
