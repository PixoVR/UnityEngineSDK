using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class ActivateObject : IStep
    {
        public void StartStep(StepItem stepItem, List<GameObject> gameObjects = null)
        { 
            foreach (var item in gameObjects)
            {
                item.SetActive(true);
            }
        }
    }
}
