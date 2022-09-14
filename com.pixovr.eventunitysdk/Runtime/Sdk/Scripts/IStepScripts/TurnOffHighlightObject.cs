using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class TurnOffHighlightObject : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("TurnOffHighlightObject : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Highlight(false);
                }
            }

            OnStepFinished?.Invoke();
        }
    }
}