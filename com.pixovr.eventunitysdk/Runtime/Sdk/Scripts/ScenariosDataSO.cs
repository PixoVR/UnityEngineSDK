using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixoVR.Event
{
    public class ScenariosDataSO : ScriptableObject
    {
        [SerializeField] public List<ScenarioInfoSO> listOfScenariosInfo = new List<ScenarioInfoSO>();

        public ScenarioInfoSO GetScenarioInfo(Scenario scenario)
        {
            var scenarioInfo = listOfScenariosInfo.SingleOrDefault(x => x.Scenario == scenario);

            if (scenarioInfo == null)
            {
                Debug.LogError($"Scenario {scenario} info not exist");
            }

            return scenarioInfo;
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            Validate();
        }

        public void Validate()
        {
            for (int i = listOfScenariosInfo.Count - 1; i >= 0; i--)
            {
                if (listOfScenariosInfo[i] == null)
                {
                    listOfScenariosInfo.RemoveAt(i);
                }
                else
                {
                    listOfScenariosInfo[i].Validate();
                }
            }
        }
#endif
    }
}