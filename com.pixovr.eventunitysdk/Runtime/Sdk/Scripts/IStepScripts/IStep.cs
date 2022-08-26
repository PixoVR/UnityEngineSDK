using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public interface IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null);
    }
}
