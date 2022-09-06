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

        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables = null)
        {
            Debug.Log("PlayVoiceOver : IStep VO:" + function.voiceOver);
            ServiceLocator.Resolve<AudioService>().PlayRepeatable(function.voiceOver, OnStepFinished);
          //  OnStepFinished?.Invoke();
        }
    }
}
