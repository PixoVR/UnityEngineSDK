using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class HighlightObject : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("HighlightObject : IStep");
            foreach (var item in interactables)
            {
                item.Highlight(true);
            }
        }
    }
}
