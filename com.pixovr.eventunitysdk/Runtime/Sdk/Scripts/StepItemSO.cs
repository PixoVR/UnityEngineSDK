using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PixoVR.Event.Attributes;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace PixoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create Step", fileName = "Step", order = 2)]
    public class StepItemSO : ScriptableObject
    {
        [ReadOnly] public string stepID;
        public List<StepFunction> functionsStep;
        public bool waitForUserAction;

        [ValueDropdown("GetStepNames")]
        public List<string> nextSteps;

        public string voiceOverIDWrongAction;

        public StepItem item
        {
            get =>
                _item ??= new StepItem()
                {
                    functionsStep = functionsStep, waitForUserAction = waitForUserAction, nextSteps = nextSteps,
                    stepID = stepID, voiceOverIDWrongAction = voiceOverIDWrongAction
                };
        }

        private StepItem _item;
#if UNITY_EDITOR
        [ReadOnly] public StepsDataSO dataOwner;

        private IEnumerable GetStepNames()
        {
            var list = new ValueDropdownList<string>();

            for (int i = 0; i < dataOwner.listOfSteps.Count; i++)
            {
                list.Add(dataOwner.listOfSteps[i].stepID);
            }

            return list;
        }

        private void OnValidate()
        {
            Validate();
        }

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
                                     .listOfSteps.Any(s => stepID.Equals(currentStepID));
            }

            return false;
        }
#endif
    }
}