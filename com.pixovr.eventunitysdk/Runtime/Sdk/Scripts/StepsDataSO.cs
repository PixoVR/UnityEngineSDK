using System.Collections.Generic;
using System.Text.RegularExpressions;
using NaughtyAttributes;
using PixoVR.Event.Attributes;
using UnityEngine;

namespace PixoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create Steps Data", fileName = "StepsData", order = 2)]
    public class StepsDataSO : ScriptableObject
    {
        [ExtendedScriptableObject] public List<StepItemSO> listOfSteps;

        public StepItemSO GetStepItem(string stepID = "")
        {
            if (stepID == string.Empty)
            {
                return listOfSteps[0];
            }

            for (int i = 0; i < listOfSteps.Count; i++)
            {
                if (listOfSteps[i].stepID == stepID)
                {
                    return listOfSteps[i];
                }
            }

            return null;
        }

        private void OnValidate()
        {
            Debug.Log($"StepsData {name} validation begin");

            for (int i = 0; i < listOfSteps.Count; i++)
            {
                var v1 = listOfSteps[i].stepID;

                if (Regex.IsMatch(v1, @"\p{IsCyrillic}"))
                {
                    Debug.LogError($"StepsData {v1} Cyrillic symbol presented!!");
                }

                for (int j = i + 1; j < listOfSteps.Count; j++)
                {
                    var v2 = listOfSteps[j].stepID;

                    if (v1.Equals(v2))
                    {
                        Debug.LogError($"StepsData {v1} duplicates at position {i}:{j}");
                    }
                }
            }

            Debug.Log($"StepsData {name} validation finish");
        }
    }
}