using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Event
{
    public class QuizInteractable : InteractableClass
    {
        [SerializeField] private QuizData _quizData;
        [SerializeField] private AudioClip sfxCorrectAnswer;
        [SerializeField] private AudioClip sfxWrongAnswer;
        
        public override void OpenInspectionMenu(string quizId)
        {
            _quizData.GetQuizItem(quizId);
            
            
            
            
            
        }
    }
}
