using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// TurnOnOff (Off) method call function
    /// </summary>
    public class TurnOffObjects : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables, Action onStepSkipped = null)
        {
            foreach (var item in interactables)
            {
                item.TurnOnOffState(false);
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}