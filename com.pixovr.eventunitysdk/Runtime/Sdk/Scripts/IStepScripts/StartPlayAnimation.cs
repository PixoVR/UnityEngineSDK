using System;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Event
{
    public class StartPlayAnimation : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("StartPlayAnimation : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.PlayForwardAnimation(true, FunctionFinished);
                }
            }
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.PlayVoiceOver
            // });
        }
    }
}