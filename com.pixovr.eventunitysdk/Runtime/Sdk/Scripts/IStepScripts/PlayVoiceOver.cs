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

        private readonly AudioService _audioService;

        public PlayVoiceOver()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }
        
        public void StartStep(StepItem stepItem,StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("PlayVoiceOver : IStep VO:" + function.voiceOver);
            _audioService.PlayRepeatable(function.voiceOver, FunctionFinished);
        }

        public void FunctionFinished()
        {
            OnStepFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.PlayVoiceOver
            // });
        }
    }
}
