using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class ActivateObject : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("ActivateObject : IStep");
            foreach (var item in interactables)
            {
                item.Interactive(true);
            }
        }
    }
}
