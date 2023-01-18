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
        [SerializeField]
        private List<ScenarioInfo> _listOfScenariosInfo;   
        
        public ScenarioInfo GetScenarioInfo(Scenario scenario)
        {
            var scenarioInfo = _listOfScenariosInfo.SingleOrDefault(x => x.Scenario == scenario);

            if(scenarioInfo == null) 
            {
                Debug.LogError($"Scenario {scenario} info not exist");
            }

            return scenarioInfo;
        }
    }

    [Serializable]
    public class ScenarioInfo
    {
        public Scenario Scenario;
        public StepsData StepsDataLink;
        public VoiceOverData VoiceOverData;
        public QuizData QuizData;
    }
}