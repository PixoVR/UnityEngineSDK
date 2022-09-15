using System;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PicoVR.Event
{
    public class StartPlayAnimation : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("StartPlayAnimation : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.PlayForwardAnimation(true,OnStepFinished);
                }
            }
          // OnStepFinished?.Invoke();
        }
    }
}