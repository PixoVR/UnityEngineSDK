using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Function is used to wait for the player to interact with the object
    /// </summary>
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