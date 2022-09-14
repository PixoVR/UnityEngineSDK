using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public interface IStep
    {
        public event Action OnStepFinished;
        
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null);
    }
}
