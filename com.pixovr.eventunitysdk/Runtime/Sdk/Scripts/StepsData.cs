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
            for (int i = 0; i < listOfSteps.Count; i++) {
                if (listOfSteps[i].GetStepID() == stepID) {
                    return listOfSteps[i];
                }
            }

            return null;
        }

        public StepItem GetNextStep(string currentStepID)
        {
            for (int i = 0; i < listOfSteps.Count-1; i++) {
                if (listOfSteps[i].GetStepID() == currentStepID) {
                    return listOfSteps[i + 1];
                }
            }

            return null;
        }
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
            if ((currentStepIndex+1) == functionsSteps.Count || currentStepIndex<0)
            {
                return null;
            }
            else
            {
                return functionsSteps[currentStepIndex+1];
            }
        }
    }
    
    [System.Serializable]
    public class FunctionStep
    {
        [SerializeField] private Function function;
        [SerializeField] public bool soloMode = true;
        // private bool IsQuiz => function != Function.Quiz ? true : false;
        
        
        [SerializeField] private List<string> itemsForActivate; //view, take, highlight, activate
        // [DrawIf("IsQuiz",false)]
        [SerializeField] private List<string> itemsForDeactivate; //turn off, close, put in place, turn off highlight
        // [DrawIf("IsQuiz",true)]
        [SerializeField] private string voiceOver;
        
        [DrawIf(nameof(function), Function.Quiz)]
        [SerializeField] private QuizParams quizParams;


        [SerializeField] private bool goToNextStepOnFinish;

        public int GetFunctionId()
        {
            return (int)function;
        }
        // [DrawIf(nameof(function), Function.Quiz)]
        // [SerializeField] private string title;
        //
        // [DrawIf(nameof(function), Function.Quiz)]
        // [SerializeField] private string description;
        //
        // [DrawIf(nameof(function), Function.Quiz)]
        // [SerializeField] private List<string> answerVariants;
    }

    [System.Serializable]
    public struct QuizParams
    {
        public string title;
        public string description;
        public List<string> answerVariants;
    }

    [System.Serializable]
    public enum Function
    {
        ActivateObject =0,
        HighlightObjects,
        PlayVoiceOver,
        OpenTheDoor,
        GrableObject,
        OutlineObjects,
        ShowTheDialog,
        Quiz
    }
}

