using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class HighlightObject : IStep
    {
        public event Action OnFunctionFinished;

        public void StartStep(
            StepItem stepItem,
            StepFunction function,
            List<InteractableClass> interactables,
            Action onStepSkipped = null
        )
        {
            Debug.Log("HighlightObject : IStep");
            var scenarioState = StatesService.GetState<ScenarioState>();

            foreach (var item in interactables)
            {
                item.Highlight(true, !scenarioState.isEvaluation);
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}