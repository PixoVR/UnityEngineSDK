using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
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
                    item.PlayForwardAnimation(false, FunctionFinished);
                }
            }
        }

        public void FunctionFinished()
        {
            OnStepFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.StartReverseAnimation
            // });
        }
    }
}