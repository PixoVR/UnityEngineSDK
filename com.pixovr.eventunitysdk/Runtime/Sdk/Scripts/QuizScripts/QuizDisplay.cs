using System;
using System.Collections.Generic;
using PixoVR.Event;
using PixoVR.Vrinput;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    public class QuizDisplay : InteractableClass
    {
        [SerializeField] private QuizData _quizData;
        [SerializeField] private StepManager _stepManager;
        [SerializeField] private TMP_Text _questionText;
        [SerializeField] private AnswerOption[] _answerOptions;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private TMP_Text _confirmText;
        [SerializeField] private TMP_Text singleText;
        [SerializeField] private AudioClip sfxCorrectAnswer;
        [SerializeField] private AudioClip sfxIncorrectAnswer;
        [SerializeField] private AudioClip sfxFixBrokenItem;
        // [Space] [SerializeField] private Toggle[] _toggles;
        [Space] [SerializeField] private bool multiple;
        private Color32 normal = new Color32(230, 144, 18, 255); //orange
        private Color32 selected = new Color32(149, 205, 6, 255); //green

        private Color32 normalCurrent = new Color32(230, 100, 18, 255); //orange
        private Color32 selectedCurrent = new Color32(112, 156, 0, 255); //green

        private Quiz currentQuiz;
        private int currentQuestion;
        private InteractableClass itemInQuestion;
        private ItemsEnum itemIdInQuestion;
        private bool isItemBroken;

        private bool isSelectedCorrectAnswer;
        private AudioService _audioService;
        
        private void OnEnable()
        {
            if (StatesService.QuizData != null)
            {
                _quizData = StatesService.QuizData;
            }
            
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        private void OnDisable()
        {
            _confirmButton.onClick.RemoveListener(OnConfirmButtonClick);
        }


        private void OnConfirmButtonClick()
        {
            if (currentQuestion < currentQuiz.Questions.Count)
            {
                if (isSelectedCorrectAnswer)
                {
                    currentQuestion += 1;
                    SetQuestionInformation();
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
                PlayVoiceOverOrSFXOnContinue();
            }
            else if (currentQuestion == currentQuiz.Questions.Count)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = ItemId
                });
                PlayVoiceOverOrSFXOnContinue();
                Hide();
            }
        }


        //when changed selected answer
        private void OnToggleChanged(Toggle toggle, bool isCorrect)
        {
            isSelectedCorrectAnswer = isCorrect;
        }

        //instantiate needed quiz

        private void SetQuestionInformation()
        {
            SetQuestionText(currentQuiz.Questions[currentQuestion-1].Question);
            SetAnswersOptions(currentQuiz.Questions[currentQuestion-1]);
        }

        private void SetAnswersOptions(QuestionInformation questionInformation)
        {
            var optionsAnswers = questionInformation.OptionsAnswers;
            itemIdInQuestion = questionInformation.BreakableObjectID;
            if ( itemIdInQuestion != ItemsEnum.None)
            {
                itemInQuestion = _stepManager.GetGameObjectByID(itemIdInQuestion);
                isItemBroken = itemInQuestion.IsBroken;
            }

            var correctAnswers = isItemBroken
                ? questionInformation.CorrectAnswerID_Broken
                : questionInformation.CorrectAnswerID_IfNotBroken;

            for (int i = 0; i < _answerOptions.Length; i++)
            {
                if (i < optionsAnswers.Count)
                {
                    _answerOptions[i].SetText(optionsAnswers[i]);
                }
                else
                {
                    _answerOptions[i].ActivateGameObject(false);
                }
            }

            foreach (var answer in correctAnswers)
            {
                _answerOptions[answer].SetCorrectOnNot(true);
            }

            // Shuffle();
        }

        private void SetQuestionText(string questionText)
        {
            _questionText.SetText(questionText);
        }

        private void PlayVoiceOverOrSFXOnContinue()
        {
            QuestionInformation questionInformation = currentQuiz.Questions[currentQuestion-1];
            if (itemInQuestion == null || itemIdInQuestion == ItemsEnum.None)
            {
                if (isSelectedCorrectAnswer) //TODO
                {
                    if (questionInformation.VO_ID_RightAnswer_NotBroken != "")
                    {
                        if (sfxCorrectAnswer != null)
                        {
                            _audioService.PlayOnlyOneVoiceFX(sfxCorrectAnswer);
                        }
                    }
                    else
                    {
                        _audioService.PlayVoice(questionInformation.VO_ID_RightAnswer_NotBroken);
                    }
                }
                else
                {
                    if (questionInformation.VO_ID_Incorrect_NotBroken != "")
                    {
                        if (sfxCorrectAnswer != null)
                        {
                            _audioService.PlayOnlyOneVoiceFX(sfxIncorrectAnswer);
                        }
                    }
                    else
                    {
                        _audioService.PlayVoice(questionInformation.VO_ID_Incorrect_NotBroken);
                    }
                }
            }
            else
            {
                if (isItemBroken)
                {
                    if (isSelectedCorrectAnswer) 
                    {
                        if (questionInformation.VO_ID_RightAnswerBroken != "")
                        {
                            _audioService.PlayOnlyOneVoiceFX(sfxCorrectAnswer);
                            //add delay
                            _audioService.PlayOnlyOneVoiceFX(sfxFixBrokenItem);
                        }
                        else
                        {
                            _audioService.PlayVoice(questionInformation.VO_ID_RightAnswerBroken);
                        }
                    }
                    else
                    {
                        if (questionInformation.VO_ID_Incorrect_Broken != "")
                        {
                            _audioService.PlayOnlyOneVoiceFX(sfxIncorrectAnswer);
                        }
                        else
                        {
                            _audioService.PlayVoice(questionInformation.VO_ID_Incorrect_Broken);
                        }
                    }
                }
                else
                {
                    if (isSelectedCorrectAnswer) 
                    {
                        if (questionInformation.VO_ID_RightAnswer_NotBroken != "")
                        {
                            _audioService.PlayOnlyOneVoiceFX(sfxCorrectAnswer);
                            //add delay
                            _audioService.PlayOnlyOneVoiceFX(sfxFixBrokenItem);
                        }
                        else
                        {
                            _audioService.PlayVoice(questionInformation.VO_ID_RightAnswer_NotBroken);
                        }
                    }
                    else
                    {
                        if (questionInformation.VO_ID_Incorrect_NotBroken != "")
                        {
                            _audioService.PlayOnlyOneVoiceFX(sfxIncorrectAnswer);
                        }
                        else
                        {
                            _audioService.PlayVoice(questionInformation.VO_ID_Incorrect_NotBroken);
                        }
                    }
                }
            }
        }
        


        protected void ColorOnClick(Toggle _toggle, bool state)
        {
            ColorBlock cb = _toggle.colors;
            cb.normalColor = ((_toggle.isOn) ? selected : normal);
            cb.selectedColor = ((_toggle.isOn) ? selectedCurrent : normalCurrent);
            cb.highlightedColor = ((_toggle.isOn) ? selected : normal);
            _toggle.colors = cb;
        }
        

        private void Hide()
        {
            // QuizDisplay.SetActive(true);
            IsActive = false;
            if (model.Length <= 1)
            {
                if (model.Length > 0)
                {
                    model[0].SetActive(false);
                }
            }
        }
        
        public void SetMultiMode()
        {
            singleText.text = "(Select a multiple options)";
        }
        
        public override void OpenInspectionMenu(string quizID)
        {
            Interactive(true);
            
            for (int i = 0; i < _answerOptions.Length; i++)
            {
                _answerOptions[i].ToggleChanged += OnToggleChanged;
            }
            _confirmButton.onClick.AddListener(OnConfirmButtonClick);
            
            // QuizDisplay.SetActive(true);
            currentQuiz = _quizData.GetQuizItem(quizID);
            
            SetQuestionText(currentQuiz.Questions[0].Question);
            SetAnswersOptions(currentQuiz.Questions[0]);
            currentQuestion = 1;
        }
    }
}