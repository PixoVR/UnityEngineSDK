using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class TransitToScene : IStep
    {
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("TransitToScene : IStep");
            interactables[0].Execute();
        }
    }
}
