using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PicoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/QuizData", fileName = "QuizData", order = 4)]
    public class QuizData : ScriptableObject
    {
        public List<Quiz> ListOfQuizzes;
    }
    
    [Serializable]
    public class Quiz
    {
        public string QuizId;
        [Space]
        public List<QuestionInformation> Questions;

    }
    
    [Serializable]
    public class QuestionInformation
    {
        public string Question;
        [Space]
        [SerializeField] public ItemsEnum ItemIDOnScene;
        public List<string> OptionsAnswers;
        public int Scoring;
        public List<int> CorrectAnswerID_IfNotBroken;
        public List<int> CorrectAnswerID_Broken;
        public string VoiceOverID_IfNotBroken;
        public string VoiceOverID_Broken;
        public string VoiceOverIncorrectAnswer;
    }
}
