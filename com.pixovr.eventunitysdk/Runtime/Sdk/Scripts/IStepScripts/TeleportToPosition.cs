using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class TeleportToPosition : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("TeleportToPosition : IStep   Teleport to " + function.itemsForAction[0]);

            interactables?[0].ActivateSetCallback(FunctionFinished);
           // FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.TeleportToPosition
            // });
        }
    }
}