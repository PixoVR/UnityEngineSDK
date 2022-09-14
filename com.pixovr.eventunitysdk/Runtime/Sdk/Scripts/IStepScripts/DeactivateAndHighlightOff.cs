using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class DeactivateAndHighlightOff : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("DeactivateAndHighlightOff : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Interactive(false);
                    item.Highlight(false);
                }
            }

            OnStepFinished?.Invoke();
        }
    }
}