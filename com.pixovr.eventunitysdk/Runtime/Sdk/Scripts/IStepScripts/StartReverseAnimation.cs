using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    ///  Function of playing the reverse animation and waiting for it to complete
    /// </summary>
    public class StartReverseAnimation : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null, Action onStepSkipped = null)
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
            OnFunctionFinished?.Invoke();
        }
    }
}