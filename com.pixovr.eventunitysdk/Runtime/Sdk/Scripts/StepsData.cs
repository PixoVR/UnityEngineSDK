using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    [CreateAssetMenu(fileName = "StepsData", menuName = "CreateStepsData", order = 3)]
    public class StepsData : ScriptableObject
    {
        public List<StepItem> listOfSteps;
    }
    
    [System.Serializable]
    public class StepItem
    {
        [SerializeField] private string stepID;
        [SerializeField] private List<FunctionStep> functionsSteps;
        [SerializeField] private string voiceOverIDForWrongAction;
    }
    
    [System.Serializable]
    public class FunctionStep
    {
        [SerializeField] private Function function;
        [SerializeField] public bool soloMode = true;
        // private bool IsQuiz => function != Function.Quiz ? true : false;
        
        // [DrawIf("IsQuiz",true)]
        [SerializeField] private List<string> itemsForActivate; //view, take, highlight, activate
        // [DrawIf("IsQuiz",true)]
        [SerializeField] private List<string> itemsForDectivate; //turn off, close, put in place, turn off highlight
        // [DrawIf("IsQuiz",true)]
        [SerializeField] private string voiceOver;
        
        [DrawIf(nameof(function), Function.Quiz)]
        [SerializeField] private QuizParams quizParams;
        
        // [DrawIf(nameof(function), Function.Quiz)]
        // [SerializeField] private string title;
        //
        // [DrawIf(nameof(function), Function.Quiz)]
        // [SerializeField] private string description;
        //
        // [DrawIf(nameof(function), Function.Quiz)]
        // [SerializeField] private List<string> answerVariants;

        [SerializeField] private bool goToNextStepOnFinish;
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

