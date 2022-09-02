using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class GrableOrInteractObject : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("GrableOrInteractObject : IStep");
            foreach (var item in interactables)
            {
                item.Execute();
            }
        }
    }
}
