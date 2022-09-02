using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class DeactivateAndHighlightOff : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("DeactivateAndHighlightOff : IStep");
            foreach (var item in interactables)
            {
                item.Interactive(false);
                item.Highlight(false);
            }
        }
    }
}
