using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class PrepareInspectionReport : IStep
    {
        public event Action OnStepFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            var listOfItems = interactables;
            listOfItems.RemoveAt(0);
            interactables?[0].PrepareInspectionReport(listOfItems);
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnStepFinished?.Invoke();
        }
    }
}
