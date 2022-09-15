using System;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PicoVR.Event
{
    public class StartReverseAnimation : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("StartReverseAnimation : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.PlayForwardAnimation(false,OnStepFinished);
                }
            }

            //OnStepFinished?.Invoke();
        }
    }
}