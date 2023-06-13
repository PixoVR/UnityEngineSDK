using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Next function execution delay in seconds function
    /// </summary>
    public class Delay : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null,
            Action onStepSkipped = null)
        {
            if (int.TryParse(function.value, out int value))
            {
                DelayInvoke(value);
            }
            else
            {
                Debug.Log("Parse error. Use int number format");
            }
        }

        private async void DelayInvoke(int delayInSeconds)
        {
            await Task.Delay(delayInSeconds * 1000);
            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}