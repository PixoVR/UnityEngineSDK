using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class ActivateAndHighlight : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("ActivateAndHighlight : IStep");
            foreach (var item in interactables)
            {
                item.Interactive(true);
                item.Highlight(true);
            }
        }
    }
}