using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixoVR.Event
{
    public class ScenariosDataSO : ScriptableObject
    {
        [SerializeField]
        public List<ScenarioInfoSO> listOfScenariosInfo;   
        
        public ScenarioInfoSO GetScenarioInfo(Scenario scenario)
        {
            var scenarioInfo = listOfScenariosInfo.SingleOrDefault(x => x.Scenario == scenario);

            if(scenarioInfo == null) 
            {
                Debug.LogError($"Scenario {scenario} info not exist");
            }

            return scenarioInfo;
        }
    }
}