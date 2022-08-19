using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class OpenTheDoor : IStep
    {
        public void StartStep(StepItem stepItem, List<GameObject> gameObjects = null)
        {
            foreach (var item in gameObjects)
            {
                //
                //item.GetComponent<>().OpenTheDoor();
            }
        }
    }
}
