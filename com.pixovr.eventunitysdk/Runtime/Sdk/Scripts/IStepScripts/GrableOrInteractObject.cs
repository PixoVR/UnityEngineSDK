using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class GrableOrInteractObject : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            // Debug.Log("GrableOrInteractObject : IStep");
            //
            // if (interactables != null)
            // {
            //     foreach (var item in interactables)
            //     {
            //         // item.Execute();
            //     }
            // }
        }
    }
}