using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    [Obsolete("Use StepsDataSO instead")]
    public class StepsData : ScriptableObject
    {
        public List<StepItem> listOfSteps;

        public StepItem GetStepItem(string stepID = "")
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