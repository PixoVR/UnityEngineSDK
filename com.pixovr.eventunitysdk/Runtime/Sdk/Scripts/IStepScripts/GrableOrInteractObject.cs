using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class GrableOrInteractObject : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
        }

        public void FunctionFinished()
        {
        }
    }
}