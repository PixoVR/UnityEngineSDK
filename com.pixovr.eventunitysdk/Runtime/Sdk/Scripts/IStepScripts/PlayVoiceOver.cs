using PixoVR.Audio;
using PixoVR.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class PlayVoiceOver : IStep
    {
        public event Action OnStepFinished;

        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("PlayVoiceOver : IStep VO:" + function.voiceOverOrAdditionalParams);
            ServiceLocator.Resolve<AudioService>().PlayRepeatable(function.voiceOverOrAdditionalParams, OnStepFinished);
        }
    }
}
