using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class PlayVoiceOver : IStep
    {
        //call ServiceLocator 
        //call ServiceLocator.AudioManager
        public void StartStep(FunctionStruct functionStruct)
        {
            // ServiceLocator.AudioManager.PlayVoiceOver(functionStruct.VoiceOverId);
        }
    }
}
