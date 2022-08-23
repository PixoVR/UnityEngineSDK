using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class HighlightObject : IStep
    {
        public void StartStep(StepItem stepItem, List<GameObject> gameObjects = null)
        {
            int layer = LayerMask.NameToLayer("Outline");
            foreach (var item in gameObjects)
            {
                item.layer = layer;
            }
        }
    }
}
