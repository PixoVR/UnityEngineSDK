using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Change general fxs volume function
    /// </summary>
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
                Debug.LogError("Audio additionalValues value not added");

                return;
            }

            var volume = function.additionalValues[0];
            var fxName = function.value;

            if (string.IsNullOrEmpty(fxName))
            {
                Debug.LogError("FxName is empty");

                return;
            }
            
            if (string.IsNullOrEmpty(volume))
            {
                Debug.LogError("Audio volume value is empty");

                return;
            }

            float volumeValue = float.Parse(volume, System.Globalization.CultureInfo.InvariantCulture);
            _audioService.SetSfxVolume(fxName,volumeValue);
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
        }
    }
}
