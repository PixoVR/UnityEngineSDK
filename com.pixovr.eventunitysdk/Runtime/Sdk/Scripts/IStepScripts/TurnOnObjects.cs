using System;
using System.Collections.Generic;
using PixoVR.Core;

namespace PixoVR.Event
{
    public class TurnOnObjects : IStep
    {
        public event Action OnFunctionFinished;
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables, Action onStepSkipped = null)
        {
            foreach (var item in interactables)
            {
                item.TurnOnOffState(true);
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
