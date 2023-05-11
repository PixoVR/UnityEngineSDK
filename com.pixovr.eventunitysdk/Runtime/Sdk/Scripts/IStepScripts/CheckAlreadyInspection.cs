using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class CheckAlreadyInspection : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(
            StepItem stepItem,
            StepFunction function,
            List<InteractableClass> interactables,
            Action onStepSkipped = null
        )
        {
            Debug.Log("CheckAlreadyInspection : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.CheckInspectionStatus();
                }
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}