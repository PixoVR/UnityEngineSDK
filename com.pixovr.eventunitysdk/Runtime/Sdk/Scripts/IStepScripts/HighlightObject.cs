using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class HighlightObject : IStep
    {
        public void StartStep(StepItem stepItem, List<GameObject> gameObjects = null)
        {
            throw new System.NotImplementedException();
        }

        public void SetActivateStatus(List<GameObject> gameObjects)
        {
            int layer = LayerMask.NameToLayer("Outline");
            foreach (var item in gameObjects)
            {
                item.layer = layer;
            }

        }
    }
}
