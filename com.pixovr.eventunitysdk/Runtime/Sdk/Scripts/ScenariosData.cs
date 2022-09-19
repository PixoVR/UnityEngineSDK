using System;
using System.Collections.Generic;
using System.Linq;
using PixoVR.Audio;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/ScenariosData", fileName = "ScenariosData", order = 1)]
    public class ScenariosData : ScriptableObject
    {
        public List<Scenarios> ListOfScenarios;
        
        public StepsData GetDataByID(string id)
        {
            return ListOfScenarios.SingleOrDefault(x => x.NameOfScenario == id).StepsDataLink;
        }
    }

    [Serializable]
    public struct Scenarios
    {
        public string NameOfScenario;
        public StepsData StepsDataLink;
        public VoiceOverData VoiceOverData;
        public QuizData QuizData;
        public int MaxScore;
    }
}