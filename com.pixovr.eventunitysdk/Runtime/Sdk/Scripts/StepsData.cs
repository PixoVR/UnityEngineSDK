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
        
        // public StepItem GetStepItem(int elementId = 0)
        // {
        //     if (elementId <= 0)
        //     {
        //         return null;
        //     }
        //     
        //     return listOfSteps[elementId];
        // }
        
      

        // public StepDataInformation GetStepInformation(string stepID = "")
        // {
        //     StepDataInformation stepDataInformation;
        //     StepItem stepItem = GetStepItem(stepID);
        //     stepDataInformation.StepID = stepItem.GetStepID();
        //     stepDataInformation.FunctionStep = stepItem.GetFunctionStruct();
        //     stepDataInformation.NextSteps = stepItem.GetNextSteps();
        //     stepDataInformation.VoiceOverIDWrongAction = stepItem.GetWrongActionVoiceOverID();
        //
        //     return stepDataInformation;
        // }
        //
        // public StepDataInformation GetElementStepInformation(int stepElementID = 0)
        // {
        //     StepDataInformation stepDataInformation;
        //     StepItem stepItem = GetStepItem(stepElementID);
        //     stepDataInformation.StepID = stepItem.GetStepID();
        //     stepDataInformation.FunctionStep = stepItem.GetFunctionStruct();
        //     stepDataInformation.NextSteps = stepItem.GetNextSteps();
        //     stepDataInformation.VoiceOverIDWrongAction = stepItem.GetWrongActionVoiceOverID();
        //
        //     return stepDataInformation;
        // }
        //
        // public List<StepDataInformation> GetListStepsInformation()
        // {
        //     List<StepDataInformation> stepsListDataInformation = new List<StepDataInformation>();
        //     for (int i = 0; i < listOfSteps.Count; i++)
        //     {
        //         stepsListDataInformation.Add(GetElementStepInformation(i));
        //     }
        //
        //     return stepsListDataInformation;
        // }
    }

    // public struct StepDataInformation
    // {
    //     public string StepID;
    //     public FunctionStruct FunctionStep;
    //     public string VoiceOverIDWrongAction;
    //     public List<string> NextSteps;
    // }
    //
    // public struct FunctionStruct
    // {
    //     public Function Function;
    //     public bool IsSoloMode;
    //     public List<ItemsEnum> ItemsForActivate;
    //     
    //     // public List<ItemsEnum> ItemsForDeactivate;
    //     public string VoiceOverId;
    //     public List<int> PercentForSetParamsOnObject;
    // }

    [System.Serializable]
    public class StepItem
    {
        [SerializeField] public string stepID;
        [SerializeField] public float delayBeforeStart;
        [SerializeField] public float delayBeforeRepeat;
        [SerializeField] public StepFunction functionStep;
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

        // public FunctionStruct GetFunctionStruct()
        // {
        //     return functionStep.GetFunctionInformation();
        // }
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


        // [SerializeField] private List<ItemsEnum> itemsForDeactivate; //turn off, close, put in place, turn off highlight
        // [DrawIf(nameof(function), Function.Quiz)] [SerializeField]
        // private QuizParams quizParams;


        public int GetFunctionId()
        {
            return (int)function;
        }


        // public FunctionStruct GetFunctionInformation()
        // {
        //     FunctionStruct functionStruct;
        //     functionStruct.Function = function;
        //     functionStruct.IsSoloMode = soloMode;
        //     functionStruct.ItemsForActivate = itemsForActivate;
        //     // functionStruct.ItemsForDeactivate = itemsForDeactivate;
        //     functionStruct.VoiceOverId = voiceOver;
        //     functionStruct.PercentForSetParamsOnObject = percentForSetParamsOnObject;
        //
        //     return functionStruct;
        // }
    }


    // [System.Serializable]
    // public struct QuizParams
    // {
    //     public string title;
    //     public string description;
    //     public List<string> answerVariants;
    // }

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
        //,Quiz
    }
}