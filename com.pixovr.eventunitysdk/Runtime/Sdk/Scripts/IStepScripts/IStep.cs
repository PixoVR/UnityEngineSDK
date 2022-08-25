using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public interface IStep
    {
        public void StartStep(StepItem stepItem, List<InteractableClass> interactables = null);
    }
}
