using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class SetDefaultStateForItem : IStep
    {
        public event Action OnFunctionFinished;
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            if (interactables != null)
            {
                foreach (var item in interactables)
                {
                    item.SetDefaultState();
                }
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            throw new NotImplementedException();
        }
    }
}
