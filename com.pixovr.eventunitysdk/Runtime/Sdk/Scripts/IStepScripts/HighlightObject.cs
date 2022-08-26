using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class HighlightObject : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            foreach (var item in interactables)
            {
                item.Highlight(true);
            }
        }
    }
}
