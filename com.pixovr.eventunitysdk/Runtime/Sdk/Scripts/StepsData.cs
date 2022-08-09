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
        public string stepID;
        public List<FunctionStep> function;
        public string voiceOverIDForWrongAction;
       
        public bool needMusicOnFinished = false;
        [DrawIf("NeedMusicOnFinished", true)]
        public GameObject scenario;
    }
    
    [System.Serializable]
    public struct FunctionStep
    {
        public Function function;
        private bool IsQuiz => function == Function.Quiz ? true : false;
        
        [DrawIf("IsQuiz",false)]
        public List<string> itemsForActivate; //view, take, highlight, activate
        [DrawIf("IsQuiz",false)]
        public List<string> itemsForDectivate; //turn off, close, put in place, turn off highlight
        [DrawIf("IsQuiz",false)]
        public string voiceOver;

        // [DrawIf(nameof(function), Function.Quiz)]
        public QuizParams QuizParams;
        // [DrawIf(nameof(function), Function.Quiz)]
        // public string title;
        //
        // [DrawIf(nameof(function), Function.Quiz)]
        // public string description;
        //
        // [DrawIf(nameof(function), Function.Quiz)]
        // public List<string> answerVariants;

        public bool goToNextStep;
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

