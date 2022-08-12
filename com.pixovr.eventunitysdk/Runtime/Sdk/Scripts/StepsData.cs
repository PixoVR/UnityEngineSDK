using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    [CreateAssetMenu(fileName = "StepsData", menuName = "CreateStepsData", order = 3)]
    public class StepsData : ScriptableObject
    {
        public List<StepItem> listOfSteps;

        public StepItem GetStepItem(string stepID)
        {
            for (int i = 0; i < listOfSteps.Count; i++)
            {
                if (listOfSteps[i].GetStepID() == stepID)
                {
                    return listOfSteps[i];
                }
            }

            return null;
        }

        public StepItem GetNextStep(string currentStepID)
        {
            for (int i = 0; i < listOfSteps.Count - 1; i++)
            {
                if (listOfSteps[i].GetStepID() == currentStepID)
                {
                    return listOfSteps[i + 1];
                }
            }

            return null;
        }

        public StepDataInformation GetStepInformation(string stepID)
        {
            StepDataInformation stepDataInformation;
            StepItem stepItem = GetStepItem(stepID);
            stepDataInformation.StepID = stepItem.GetStepID();
            stepDataInformation.FunctionsSteps = stepItem.GetListOfFunctionStructs();
            stepDataInformation.VoiceOverIDWrongAction = stepItem.GetWrongActionVoiceOverID();

            return stepDataInformation;
        }
    }

    public struct StepDataInformation
    {
        public string StepID;
        public List<FunctionStruct> FunctionsSteps;
        public string VoiceOverIDWrongAction;
    }

    public struct FunctionStruct
    {
        public Function Function;
        public bool IsSoloMode;
        public List<string> ItemsForActivate;
        public List<string> ItemsForDeactivate;
        public string VoiceOverId;
        public List<int> PercentForSetParamsOnObject;
        // public string Title;
        // public string Description;
        // public List<string> AnswerVariants;
        public string NextStepOnFinish;
    }

    [System.Serializable]
    public class StepItem
    {
        [SerializeField] private string stepID;
        [SerializeField] private List<FunctionStep> functionsSteps;
        [SerializeField] private string voiceOverIDForWrongAction;

        public string GetStepID()
        {
            return stepID;
        }

        public List<FunctionStep> GetListOfFunctionSteps()
        {
            return functionsSteps;
        }

        public string GetWrongActionVoiceOverID()
        {
            return voiceOverIDForWrongAction;
        }

        public FunctionStep GetNextFunctionStep(int currentStepIndex)
        {
            if ((currentStepIndex + 1) == functionsSteps.Count || currentStepIndex < 0)
            {
                return null;
            }
            else
            {
                return functionsSteps[currentStepIndex + 1];
            }
        }

        public List<FunctionStruct> GetListOfFunctionStructs()
        {
            List<FunctionStruct> listOfFunctionStructs = new List<FunctionStruct>();
            for (int i = 0; i < functionsSteps.Count; i++)
            {
                listOfFunctionStructs.Add(functionsSteps[i].GetFunctionInformation());
            }

            return listOfFunctionStructs;
        }
    }

    [System.Serializable]
    public class FunctionStep
    {
        [SerializeField] private Function function;
        [SerializeField] private bool soloMode = true;

        [SerializeField] private List<string> itemsForActivate; //view, take, highlight, activate

        [SerializeField] private List<string> itemsForDeactivate; //turn off, close, put in place, turn off highlight

        [SerializeField] private List<int> percentForSetParamsOnObject;

        [SerializeField] private string voiceOver;

        // [DrawIf(nameof(function), Function.Quiz)] [SerializeField]
        // private QuizParams quizParams;

        [SerializeField] private string nextStepId;

        public int GetFunctionId()
        {
            return (int)function;
        }


        public FunctionStruct GetFunctionInformation()
        {
            FunctionStruct functionStruct;
            functionStruct.Function = function;
            functionStruct.IsSoloMode = soloMode;
            functionStruct.ItemsForActivate = itemsForActivate;
            functionStruct.ItemsForDeactivate = itemsForDeactivate;
            functionStruct.VoiceOverId = voiceOver;
            functionStruct.PercentForSetParamsOnObject = percentForSetParamsOnObject;
            // functionStruct.Title = quizParams.title;
            // functionStruct.Description = quizParams.description;
            // functionStruct.AnswerVariants = quizParams.answerVariants;
            functionStruct.NextStepOnFinish = nextStepId;
            return functionStruct;
        }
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
        // Quiz
    }
}