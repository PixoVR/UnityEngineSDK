using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Interactive (true) method call and highlight on objects function 
    /// </summary>
    public class ActivateAndHighlight : IStep
    {
        public event Action OnFunctionFinished;

        /// <summary>
        /// Activate grab posibility and highlight interactable objects
        /// </summary>
        /// <param name="stepItem"></param>
        /// <param name="function"></param>
        /// <param name="interactables"></param>
        /// <param name="onStepSkipped"></param>
        public void StartStep(
            StepItem stepItem,
            StepFunction function,
            List<InteractableClass> interactables,
            Action onStepSkipped = null
        )
        {
            Debug.Log("ActivateAndHighlight : IStep");

            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.Interactive(true);

                    item.Highlight(true);
                }
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}