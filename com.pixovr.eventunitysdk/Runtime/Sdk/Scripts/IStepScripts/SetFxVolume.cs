using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class SetFxVolume : IStep
    {
        private readonly AudioService _audioService;

        public event Action OnFunctionFinished;

        public SetFxVolume()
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

            var fxName = function.additionalValues[0];

            if (string.IsNullOrEmpty(fxName))
            {
                Debug.LogError("Audio volume value is empty");

                return;
            }

            if (float.TryParse(fxName, out float value))
            {
                _audioService.SetSfxVolume(fxName,value);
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
