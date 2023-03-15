using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
   // [CreateAssetMenu(menuName = "Scenarios Data Menu/Create Steps Data", fileName = "StepsData", order = 2)]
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
                for (int j = i+1; j < listOfSteps.Count; j++)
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

    [Serializable]
    public class StepItem
    {
        [SerializeField] public string stepID;
        [Space]
        [SerializeField] public List<StepFunction> functionsStep;
        [SerializeField] public bool waitForUserAction;
        [SerializeField] public List<string> nextSteps;
        [SerializeField] public string voiceOverIDWrongAction;
    }

    [Serializable]
    public class StepFunction
    {
        [SerializeField] public Function function;
        [Space]
        [FormerlySerializedAs("voiceOver")] // TODO remove in future
        [SerializeField] public string value;
        [SerializeField] public List<ItemsEnum> itemsForAction; //view, take, highlight, activate
        [SerializeField] public bool waitForDone;

        public int GetFunctionId()
        {
            return (int)function;
        }
    }

    [Serializable]
    public enum Function
    {
        None = -1,
        ActivateObject = 0,
        DeactivateObject = 12,
        HighlightObjects = 1,
        TurnOffHighlightObject = 7,
        ActivateAndHighlight = 2,
        DeactivateAndHighlightOff = 3,
        PlayVoiceOver = 4,
        OpenTheDoor = 5,
        GrableOrInteractObject = 6,
        TeleportToPosition = 9,
        TransitToScene = 10,
        WaitingForChoice = 11, //function which waiting for result of user action with item state after action
        StartPlayAnimation = 13,
        StartReverseAnimation = 14,
        OpenInspectionMenuForItem = 15,
        PrepareInspectionReport = 20,
        OpenInteractionMenuForItem = 16,
        GenerateBreakdown = 17,
        TurnOffObjects = 18,
        TurnOnObjects = 19,
        SetDefaultState = 21,
        HighlightOnSelection = 22,
        Delay = 23
    }
}