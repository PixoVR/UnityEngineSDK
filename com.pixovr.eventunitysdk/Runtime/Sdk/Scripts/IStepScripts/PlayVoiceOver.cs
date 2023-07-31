using PixoVR.Audio;
using PixoVR.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    /// <summary>
    /// Voice over play function
    /// </summary>
    public class PlayVoiceOver : IStep
    {
        public event Action OnFunctionFinished;

        private readonly AudioService _audioService;

        public PlayVoiceOver()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables, Action onStepSkipped = null)
        {
            Debug.Log("PlayVoiceOver : IStep VO:" + function.value);

            var voiceOverData = _audioService.GetOverOverData(function.value);
            if (voiceOverData == null)
            {
                OnFunctionFinished?.Invoke();
                return;
            }


            var guideModeState = StatesService.GetState<GuideModeState>();
            if (!guideModeState.IsModeActive)
            {
                if (voiceOverData.isGuided)
                {
                    _audioService.UpdateLastRepeatable(function.value);
                    FunctionFinished();
                    onStepSkipped.Invoke();
                }
                else
                {
                    _audioService.PlayRepeatable(function.value);
                    _audioService.SetRepeatableSoundVolume(1);
                    _audioService.RepeatableAudioStopped += FunctionFinished;
                }
            }
            else
            {
                EventBetter.Raise(new GuideVoiceOverPlayEvent()
                {
                    VoiceOverName = function.value
                });
                
                _audioService.PlayRepeatable(function.value);
                
                if (guideModeState.IsSoundEnabled)
                {
                    _audioService.SetRepeatableSoundVolume(1);
                }
                else
                {
                    _audioService.MuteRepeatableSound();
                }
                
                _audioService.RepeatableAudioStopped += FunctionFinished;
            }
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();

            _audioService.RepeatableAudioStopped -= FunctionFinished;
        }
    }

    public class GuideVoiceOverPlayEvent
    {
        public string VoiceOverName { get; set; }
    }
}
