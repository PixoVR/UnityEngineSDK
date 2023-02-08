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
    }
}