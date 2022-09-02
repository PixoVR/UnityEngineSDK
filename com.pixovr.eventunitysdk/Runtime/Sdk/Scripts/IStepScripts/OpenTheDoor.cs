using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class OpenTheDoor : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("OpenTheDoor : IStep");
            foreach (var item in interactables)
            {
                item.Execute();
            }
        }
    }
}
