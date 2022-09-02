using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class TeleportToPosition : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("TeleportToPosition : IStep   Teleport to " + function.itemsForAction[0]);
            interactables[0].Execute();
            OnStepFinished?.Invoke();
        }
    }
}
