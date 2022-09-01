using System.Collections.Generic;
using PicoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace PicoVR.Event
{
    public class PlayVoiceOver : IStep
    {
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null)
        {
            ServiceLocator.Resolve<AudioService>().PlayRepeatable(function.voiceOver);
            Debug.Log("Play VO__" + function.voiceOver);
        }
    }
}
