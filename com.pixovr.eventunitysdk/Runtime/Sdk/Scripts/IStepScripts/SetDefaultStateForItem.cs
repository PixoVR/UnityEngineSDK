using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Function of returning an object to its initial state
    /// </summary>
    public class SetDefaultStateForItem : IStep
    {
        public event Action OnFunctionFinished;
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
        {
            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.SetDefaultState();
                }
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
        }
    }
}
