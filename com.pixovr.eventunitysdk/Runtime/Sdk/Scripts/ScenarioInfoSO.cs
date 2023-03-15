using System;
using PixoVR.Audio;
using UnityEngine;

namespace PixoVR.Event
{
    public class ScenarioInfoSO : ScriptableObject
    {
        public Scenario Scenario;
        public StepsDataSO StepsDataLink;
        public VoiceOverData VoiceOverData;
        public QuizData QuizData;

#if UNITY_EDITOR
        public void Validate()
        {
            StepsDataLink?.Validate();
        }
#endif
    }
}