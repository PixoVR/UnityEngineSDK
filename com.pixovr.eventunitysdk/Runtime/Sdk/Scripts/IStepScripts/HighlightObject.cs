using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class HighlightObject : IStep
    {
        public void StartStep(StepItem stepItem, List<IInteractable> gameObjects)
        {
            foreach (var item in gameObjects)
            {
                item.Highlight(true);
            }
        }
    }
}
