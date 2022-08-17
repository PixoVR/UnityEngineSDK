using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class PlayVoiceOver : IStep
    {
        //call ServiceLocator 
        //call ServiceLocator.AudioManager
        public void StartStep(StepItem stepItem, List<GameObject> gameObjects = null)
        {
            Debug.Log("Play VO__");
            // ServiceLocator.AudioManager.PlayVoiceOver(functionStruct.VoiceOverId);
        }

    }
}
