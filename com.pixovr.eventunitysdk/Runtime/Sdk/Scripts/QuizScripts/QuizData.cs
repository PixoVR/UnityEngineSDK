using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/QuizData", fileName = "QuizData", order = 4)]
    public class QuizData : ScriptableObject
    {
        public List<Quiz> ListOfQuizzes;
        
        public Quiz GetQuizItem(string quizID = "")
        {
            if (quizID.Trim() == string.Empty)
            {
                return null;
            }

            var quiz = ListOfQuizzes.FirstOrDefault(s => s.QuizId.Trim() == quizID);

            return quiz;
        }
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
        [SerializeField] public ItemsEnum BreakableObjectID;
        public List<string> OptionsAnswers;
        public int Scoring;
        public string VO_ID_DescriptionForAnswer;
        public List<int> CorrectAnswerID_IfNotBroken;
        public List<int> CorrectAnswerID_Broken;
        public List<int> CorrectAnswerID_AdditionalBroken;
        public string VO_ID_RightAnswer_NotBroken;
        public string VO_ID_Incorrect_NotBroken;
        public string VO_ID_RightAnswerBroken;
        public string VO_ID_Incorrect_Broken;        
        public string VO_ID_RightAnswerAdditionalBroken;
        public string VO_ID_Incorrect_AdditionalBroken;
        [SerializeField] private string CorrectAnswer;
        [SerializeField] private string SelectedAnswer;
        [SerializeField] private bool IsAnswerCorrect = false;

        public string GetSelectedAnswer()
        {
            return SelectedAnswer;
        }
        
        public string GetCorrectAnswer()
        {
            return CorrectAnswer;
        }

        public void SetCorrectAnswer(string correct)
        {
            CorrectAnswer = correct;
        }

        public bool GetIsAnswerCorrect()
        {
            return IsAnswerCorrect;
        }

        public int GetEarnedScoring()
        {
            return IsAnswerCorrect ? Scoring : 0;
        }

        public int GetMaxScoring()
        {
            return Scoring;
        }
        
        public void SetSelectedAnswer(string userAnswer)
        {
            SelectedAnswer = userAnswer;
        }
        
        public void SetCorrectnessSelectedAnswer(bool isCorrect)
        {
            IsAnswerCorrect = isCorrect;
        }
    }
}
