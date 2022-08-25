using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class OpenTheDoor : IStep
    {
        public void StartStep(StepItem stepItem, List<InteractableClass> interactables = null)
        {
            foreach (var item in interactables)
            {
                item.Execute();
            }
        }
    }
}
