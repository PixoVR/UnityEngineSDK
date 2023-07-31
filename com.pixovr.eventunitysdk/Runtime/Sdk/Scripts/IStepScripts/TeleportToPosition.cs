using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Function of waiting for the player to teleport to a position
    /// </summary>
    public class TeleportToPosition : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables, Action onStepSkipped = null)
        {
            Debug.Log("TeleportToPosition : IStep   Teleport to " + function.itemsForAction[0]);

            interactables?[0].ActivateSetCallback(FunctionFinished);
           // FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}