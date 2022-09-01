using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class TurnOffHighlightObject : IStep
    {
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            foreach (var item in interactables)
            {
                item.Highlight(false);
            }
        }
    }
}
