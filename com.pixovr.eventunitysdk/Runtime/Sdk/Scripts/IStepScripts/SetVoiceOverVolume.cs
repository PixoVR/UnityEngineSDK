using System;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Change general voice overs volume functions
    /// </summary>
    public class SetVoiceOverVolume : IStep
    {
        private readonly AudioService _audioService;

        public event Action OnFunctionFinished;

        public SetVoiceOverVolume()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null,
            Action onStepSkipped = null)
        {
            Debug.Log("SetVoiceOverVolume : IStep VO:" + function.value);

            FunctionFinished();

            if (function.additionalValues.Length == 0)
            {
                Debug.LogError("Audio volume value not added");

                return;
            }

            var voiceOverVolume = function.additionalValues[0];

            if (string.IsNullOrEmpty(voiceOverVolume))
            {
                Debug.LogError("Audio volume value is empty");

                return;
            }

            if (float.TryParse(voiceOverVolume, out float value))
            {
                _audioService.SetRepeatableSoundVolume(value);
            }

            else
            {
                Debug.LogError("Value is not number value");
            }
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}