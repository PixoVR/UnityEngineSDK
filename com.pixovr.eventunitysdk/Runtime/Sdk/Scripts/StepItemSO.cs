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
        [SerializeField] public string stepID;

        [Space] [SerializeField] public List<StepFunction> functionsStep;

        [SerializeField] public bool waitForUserAction;

        [SerializeField, StepIDDropdown] public List<string> nextSteps;
        [SerializeField] public string voiceOverIDWrongAction;

#if UNITY_EDITOR
        public StepsDataSO dataOwner;

        private void OnValidate()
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
                                     .listOfSteps.Any(s => s.stepID.Equals(currentStepID));
            }

            return false;
        }
#endif
    }
}