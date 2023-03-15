using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PixoVR.Event.Attributes;
using UnityEditor;
using UnityEngine;

namespace PixoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create Step", fileName = "Step", order = 2)]
    public class StepItemSO : ScriptableObject
    {
        public StepItem item = new StepItem();

#if UNITY_EDITOR
        [HideInInspector] public StepsDataSO dataOwner;

        public void Validate()
        {
            var stepDataPath = Path.GetDirectoryName(Path.GetDirectoryName(AssetDatabase.GetAssetPath(this)));

            // Find all Texture2Ds that have 'co' in their filename, that are labelled with 'architecture' and are placed in 'MyAwesomeProps' folder
            string[] guids = AssetDatabase.FindAssets("t:StepsDataSO", new[] {stepDataPath});

            foreach (string guid in guids)
            {
                dataOwner = AssetDatabase.LoadAssetAtPath<StepsDataSO>(AssetDatabase.GUIDToAssetPath(guid));
            }
        }

        public bool ValidateID(string currentStepID)
        {
            var stepDataPath = Path.GetDirectoryName(Path.GetDirectoryName(AssetDatabase.GetAssetPath(this)));

            // Find all Texture2Ds that have 'co' in their filename, that are labelled with 'architecture' and are placed in 'MyAwesomeProps' folder
            string[] guids = AssetDatabase.FindAssets("t:StepsDataSO", new[] {stepDataPath});

            foreach (string guid in guids)
            {
                return !AssetDatabase.LoadAssetAtPath<StepsDataSO>(AssetDatabase.GUIDToAssetPath(guid))
                                     .listOfSteps.Any(s => item.stepID.Equals(currentStepID));
            }

            return false;
        }
#endif
    }
}