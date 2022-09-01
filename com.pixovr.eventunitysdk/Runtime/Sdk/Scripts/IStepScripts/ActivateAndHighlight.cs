using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class ActivateAndHighlight : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            foreach (var item in interactables)
            {
                item.Interactive(false);
                item.Highlight(true);
            }
        }
    }
}