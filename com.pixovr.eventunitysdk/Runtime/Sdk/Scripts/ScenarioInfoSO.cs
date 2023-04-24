using System;
using PixoVR.Audio;
using Sirenix.OdinInspector;
using UnityEngine;

namespace PixoVR.Event
{
    public class ScenarioInfoSO : ScriptableObject
    {
        public Scenario Scenario;
        public VoiceOverData VoiceOverData;
        public QuizData QuizData;
        [InlineEditor] public StepsDataSO StepsDataLink;

#if UNITY_EDITOR
        public void Validate()
        {
            StepsDataLink?.Validate();
            StepsDataLink.owner = this;
        }
#endif
    }
}