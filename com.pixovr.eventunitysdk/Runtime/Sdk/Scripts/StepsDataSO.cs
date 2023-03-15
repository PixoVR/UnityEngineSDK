using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using PixoVR.Event.Attributes;
#if UNITY_EDITOR
using PixoVR.Event.Editor;
using UnityEditor;
#endif
using UnityEngine;

namespace PixoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create Steps Data", fileName = "StepsData", order = 2)]
    public class StepsDataSO : ScriptableObject
    {
        [StepItemScriptableObject] public List<StepItemSO> listOfSteps;

#if UNITY_EDITOR
        public void Rebuild()
        {
            var scenarioPath = $"{Path.GetDirectoryName(AssetDatabase.GetAssetPath(this))}";

            var stepsPath = $"{scenarioPath}/{ScenarioEditorWindow.StepsDirectoryName}";

            listOfSteps = new List<StepItemSO>();

            // Find all Texture2Ds that have 'co' in their filename, that are labelled with 'architecture' and are placed in 'MyAwesomeProps' folder
            string[] guids = AssetDatabase.FindAssets("t:StepItemSO", new[] {stepsPath});

            foreach (string guid in guids)
            {
                listOfSteps.Add(AssetDatabase.LoadAssetAtPath<StepItemSO>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            listOfSteps.Sort((s, s2) => String.Compare(s.item.stepID, s2.item.stepID, StringComparison.Ordinal));
            EditorUtility.SetDirty(this);
        }

        public StepItem GetStepItem(string stepID = "")
        {
            if (stepID == string.Empty)
            {
                return listOfSteps[0].item;
            }

            for (int i = 0; i < listOfSteps.Count; i++)
            {
                if (listOfSteps[i].item.stepID == stepID)
                {
                    return listOfSteps[i].item;
                }
            }

            return null;
        }

        public void Validate()
        {
            Rebuild();
            Debug.Log($"StepsData {name} validation begin");

            for (int i = 0; i < listOfSteps.Count; i++)
            {
                listOfSteps[i].Validate();
                var v1 = listOfSteps[i].item.stepID;

                if (Regex.IsMatch(v1, @"\p{IsCyrillic}"))
                {
                    Debug.LogError($"StepsData {v1} Cyrillic symbol presented!!");
                }

                for (int j = i + 1; j < listOfSteps.Count; j++)
                {
                    var v2 = listOfSteps[j].item.stepID;

                    if (v1.Equals(v2))
                    {
                        Debug.LogError($"StepsData {v1} duplicates at position {i}:{j}");
                    }
                }
            }

            Debug.Log($"StepsData {name} validation finish");
        }
#endif
    }
}