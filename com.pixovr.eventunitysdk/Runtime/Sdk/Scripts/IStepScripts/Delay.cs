using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace PixoVR.Event
{
    public class Delay : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null,
            Action onStepSkipped = null)
        {
            var seconds = Int32.Parse(function.value);
            DelayInvoke(seconds);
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