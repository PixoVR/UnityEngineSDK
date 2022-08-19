using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    [CreateAssetMenu(fileName = "StepsData", menuName = "CreateStepsData", order = 3)]
    public class StepsData : ScriptableObject
    {
        public List<StepItem> listOfSteps;

        public StepItem GetStepItem(string stepID = "")
        {
            if (stepID == "")
            {
                return listOfSteps[0];
            }

            for (int i = 0; i < listOfSteps.Count; i++)
            {
                if (listOfSteps[i].GetStepID() == stepID)
                {
                    return listOfSteps[i];
                }
            }

            return null;
        }
    }
    
    [System.Serializable]
    public class StepItem
    {
        [SerializeField] public string stepID;
        [SerializeField] public float delayBeforeStart;
        [SerializeField] public float delayAfterStart;
        [SerializeField] public StepFunction functionStep;
        [SerializeField] public bool waitForUserAction;
        [SerializeField] public List<string> nextSteps;
        [SerializeField] public string voiceOverIDWrongAction;

        public string GetStepID()
        {
            return stepID;
        }

        public StepFunction GetFunctionStep()
        {
            return functionStep;
        }

        public string GetWrongActionVoiceOverID()
        {
            return voiceOverIDWrongAction;
        }

        public List<string> GetNextSteps()
        {
            return nextSteps;
        }
    }

    [System.Serializable]
    public class StepFunction
    {
        [SerializeField] public Function function;
        [SerializeField] public bool soloMode = true;
        [SerializeField] public List<ItemsEnum> itemsForActivate; //view, take, highlight, activate
        [SerializeField] public List<int> percentForSetParamsOnObject;
        [SerializeField] public string voiceOver;
        [SerializeField] public string nextStepId;

        // [DrawIf(nameof(function), Function.Quiz)] [SerializeField]
        public int GetFunctionId()
        {
            return (int)function;
        }
    }

    [System.Serializable]
    public enum Function
    {
        ActivateObject = 0,
        HighlightObjects,
        PlayVoiceOver,
        OpenTheDoor,
        GrableObject,
        OutlineObjects,
        
        ShowTheDialog
    }
}