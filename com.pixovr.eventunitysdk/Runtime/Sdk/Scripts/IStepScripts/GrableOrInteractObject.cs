using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class GrableOrInteractObject : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null)
        {
            foreach (var item in interactables)
            {
                item.Execute();
            }
        }
    }
}
