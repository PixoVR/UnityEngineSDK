using PixoVR.Audio;
using PixoVR.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class PlayVoiceOver : IStep
    {
        public event Action OnFunctionFinished;

        private readonly AudioService _audioService;

        public PlayVoiceOver()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables)
        {
            Debug.Log("PlayVoiceOver : IStep VO:" + function.voiceOver);

            var voiceOverData = _audioService.GetOverOverData(function.voiceOver);

            if (!StatesService.GuideModeState.IsModeActive)
            {
                if (voiceOverData.isGuided)
                {
                    FunctionFinished();
                }

                else
                {
                    _audioService.PlayRepeatable(function.voiceOver);

                    _audioService.RepeatableAudioStopped += FunctionFinished;
                }
            }

            else
            {
                if (voiceOverData.isGuided)
                {
                    EventBetter.Raise(new GuideVoiceOverPlayEvent()
                    {
                        VoiceOverName = function.voiceOver
                    });
                }

                _audioService.PlayRepeatable(function.voiceOver);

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
