using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class PlayVoiceOver : IStep
    {
        public void StartStep(StepItem stepItem, List<GameObject> gameObjects = null)
        {
            Debug.Log("Play VO__" + stepItem.functionStep.voiceOver);
        }
    }
}
