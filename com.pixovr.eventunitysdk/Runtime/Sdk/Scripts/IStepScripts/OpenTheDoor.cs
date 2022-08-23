using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class OpenTheDoor : IStep
    {
        public void StartStep(StepItem stepItem, List<IInteractable> gameObjects = null)
        {
            foreach (var item in gameObjects)
            {
                item.Execute();
            }
        }
    }
}
