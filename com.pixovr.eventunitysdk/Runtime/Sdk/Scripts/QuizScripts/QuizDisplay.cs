using System;
using PixoVR.Vrinput;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;


namespace PixoVR.Event
{
    public class QuizDisplay : InteractableClass
    {
        [Space] 
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private NearWaypoint _nearWaypoint;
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
        [SerializeField] private AudioClip sfxClick;
        
        private Quiz currentQuiz;
        [SerializeField] private int currentQuestion;
        private string selectedAnswer;
        private string correctAnswer;
        private InteractableClass itemInQuestion;
        private ItemsEnum itemIdInQuestion;
        private bool isItemBroken;

        private bool isSelectedCorrectAnswer;
        private AudioService _audioService;
        private bool _isAlreadySubscribed = false;
        private bool answerSaved = false;
        public int selectedAnswerOptionID = 5;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        private void OnEnable()
        {
            if (StatesService.QuizData != null)
            {
                _quizData = StatesService.QuizData;
            }
            _confirmButton.interactable = false;
            ClearAnswersHistory();
            SubscribeOnButtons();
        }

        private void SubscribeOnButtons()
        {
            if (_isAlreadySubscribed) return;
            for (int i = 0; i < _answerOptions.Length; i++)
            {
                _answerOptions[i].ToggleChanged += OnToggleChanged;
                _answerOptions[i].toggleID = i;
            }

            _confirmButton.onClick.AddListener(OnConfirmButtonClick);
            _confirmButton.interactable = false;
        }

        private void ClearAnswersHistory()
        {
            foreach (var quiz in _quizData.ListOfQuizzes)
            {
                foreach (var question in quiz.Questions)
                {
                    question.SetCorrectAnswer(string.Empty);
                    question.SetSelectedAnswer(string.Empty);
                    question.SetCorrectnessSelectedAnswer(false);
                }
            }
        }

        private void OnDisable()
        {
            _confirmButton.onClick.RemoveListener(OnConfirmButtonClick);
        }

        private void OnConfirmButtonClick()
        {
            if(selectedAnswerOptionID == 5) return;
            PlayVoiceOverOrSFXOnContinue();
            OnConfirmButtonAfterPlayMusic();
        }
        
        private void OnConfirmButtonAfterPlayMusic()
        {
            _confirmButton.interactable = false;

            if (currentQuestion < currentQuiz.Questions.Count -1)
            {
                if (!answerSaved)
                {   
                    answerSaved = true;
                    currentQuiz.Questions[currentQuestion].SetSelectedAnswer(selectedAnswer);
                    currentQuiz.Questions[currentQuestion].SetCorrectnessSelectedAnswer(isSelectedCorrectAnswer);
                }


                if (isSelectedCorrectAnswer)
                {
                    if (itemIdInQuestion != ItemsEnum.None)
                    {
                        RepairObject(currentQuiz.Questions[currentQuestion].BreakableObjectID);
                    }
                    answerSaved = false;
                    currentQuestion += 1;
                    SetQuestionInformation();
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
            }
            else if (currentQuestion == currentQuiz.Questions.Count - 1)
            {
                if (!answerSaved)
                {
                    answerSaved = true;
                    currentQuiz.Questions[currentQuestion].SetSelectedAnswer(selectedAnswer);
                }

                if (isSelectedCorrectAnswer)
                {
                    if (itemIdInQuestion != ItemsEnum.None)
                    {
                        RepairObject(currentQuiz.Questions[currentQuestion].BreakableObjectID);
                    }
                    answerSaved = false;
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = ItemId
                    });
                    Hide();
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
            }

            selectedAnswerOptionID = 5;
        }
        
        private void OnToggleChanged(Toggle toggle, string selectedAns, bool isCorrect, int optionID)
        {
            _audioService.PlayFX(sfxClick);
            selectedAnswer = selectedAns;
            isSelectedCorrectAnswer = isCorrect;
            selectedAnswerOptionID = optionID;
            _confirmButton.interactable = true;
        }

        private void RepairObject(ItemsEnum itemId)
        {
            _stepManager.GetGameObjectByID(itemId).RepairElement();
        }

        private void SetQuestionInformation()
        {
            _confirmButton.interactable = false;
            SetQuestionText(currentQuiz.Questions[currentQuestion].Question);
            SetAnswersOptions(currentQuiz.Questions[currentQuestion]);
        }

        private void SetAnswersOptions(QuestionInformation questionInformation)
        {
            var optionsAnswers = questionInformation.OptionsAnswers;
            itemIdInQuestion = questionInformation.BreakableObjectID;
            var VO_Description = questionInformation.VO_ID_DescriptionForAnswer;
            if (VO_Description != String.Empty)
            {
                // _audioService.PlayVoice(VO_Description);
                PlayVoiceOver(VO_Description);
            }

            isItemBroken = false;
            if (itemIdInQuestion != ItemsEnum.None)
            {
                itemInQuestion = _stepManager.GetGameObjectByID(itemIdInQuestion);
                isItemBroken = itemInQuestion.IsBroken;
            }

            var correctAnswers = isItemBroken
                ? questionInformation.CorrectAnswerID_Broken
                : questionInformation.CorrectAnswerID_IfNotBroken;
            
            foreach (var answerOption in _answerOptions)
            {
                answerOption.gameObject.SetActive(true);
            }
            
            for (int i = 0; i < _answerOptions.Length; i++)
            {
                if (i < optionsAnswers.Count)
                {
                    _answerOptions[i].SetText(optionsAnswers[i]);
                    _answerOptions[i].SetCorrectOnNot(false);
                }
                else
                {
                    _answerOptions[i].ActivateGameObject(false);
                }
            }

            foreach (var answer in correctAnswers)
            {
                var answers = questionInformation.OptionsAnswers;
                currentQuiz.Questions[currentQuestion].SetCorrectAnswer(answers[answer]);
                _answerOptions[answer].SetCorrectOnNot(true);
            }
        }

        private void PlayVoiceOver(string idVo)
        {
            var voiceOverData = _audioService.GetOverOverData(idVo);

            if (!StatesService.GuideModeState.IsModeActive)
            {
                if (voiceOverData.isGuided)
                {
                    _audioService.UpdateLastRepeatable(idVo);
                }
                else
                {
                    _audioService.PlayRepeatable(idVo);
                }
            }

            else
            {
                EventBetter.Raise(new GuideVoiceOverPlayEvent()
                {
                    VoiceOverName = idVo
                });
                
                _audioService.PlayRepeatable(idVo);
            }
        }

        private void SetQuestionText(string questionText)
        {
            _questionText.SetText(questionText);
        }

        private void PlayVoiceOverOrSFXOnContinue()
        {
            if (_audioService == null)
            {
                _audioService = ServiceLocator.Resolve<AudioService>();
            }

            _audioService.StopPlaying();
            _audioService.StopAllVoiceOvers();

            QuestionInformation questionInformation = currentQuiz.Questions[currentQuestion];
            if (itemInQuestion == null || itemIdInQuestion == ItemsEnum.None)
            {
                if (isSelectedCorrectAnswer) //TODO
                {
                    if (questionInformation.VO_ID_RightAnswer_NotBroken == string.Empty)
                    {
                        if (sfxCorrectAnswer != null)
                        {
                            _audioService.PlayOnlyOneFX(sfxCorrectAnswer);
                        }
                    }
                    else
                    {
                        _audioService.PlayVoice(questionInformation.VO_ID_RightAnswer_NotBroken);
                    }
                }
                else
                {
                    if (questionInformation.VO_ID_Incorrect_NotBroken == string.Empty)
                    {
                        if (sfxCorrectAnswer != null)
                        {
                            _audioService.PlayFX(sfxIncorrectAnswer);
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
                        if (questionInformation.VO_ID_RightAnswerBroken == string.Empty)
                        {
                            _audioService.PlayFX(sfxCorrectAnswer);
                            _audioService.PlayFX(sfxFixBrokenItem);
                        }
                        else
                        {
                            _audioService.PlayVoice(questionInformation.VO_ID_RightAnswerBroken);
                            _audioService.PlayFX(sfxFixBrokenItem);
                            
                        }
                    }
                    else
                    {
                        if (questionInformation.VO_ID_Incorrect_Broken == string.Empty)
                        {
                            _audioService.PlayOnlyOneFX(sfxIncorrectAnswer);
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
                        if (questionInformation.VO_ID_RightAnswer_NotBroken == string.Empty)
                        {
                            _audioService.PlayFX(sfxCorrectAnswer);
                        }
                        else
                        {
                            _audioService.PlayVoice(questionInformation.VO_ID_RightAnswer_NotBroken);
                        }
                    }
                    else
                    {
                        if (questionInformation.VO_ID_Incorrect_NotBroken == string.Empty)
                        {
                            _audioService.PlayFX(sfxIncorrectAnswer);
                        }
                        else
                        {
                            _audioService.PlayVoice(questionInformation.VO_ID_Incorrect_NotBroken);
                        }
                    }
                }
            }
        }

        private void Hide()
        {
            _confirmButton.interactable = false;
            Interactive(false);
        }

        public void SetMultiMode()
        {
            singleText.text = "(Select a multiple options)";
        }

        public override void OpenInspectionMenu(string quizID)
        {
            _confirmButton.interactable = false;
            Interactive(true);
            currentQuestion = 0;

            for (int i = 0; i < _answerOptions.Length; i++)
            {
                _answerOptions[i].ToggleChanged += OnToggleChanged;
            }
            currentQuiz = _quizData.GetQuizItem(quizID);

            SetQuestionText(currentQuiz.Questions[0].Question);
            SetAnswersOptions(currentQuiz.Questions[0]);
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
            _canvasGroup.alpha = state ? 1 : 0;
            _canvasGroup.blocksRaycasts = state;
            _canvasGroup.interactable = state;
            _confirmButton.interactable = false;
            if (state)
            {
                _nearWaypoint.CheckNearestPoint();
            }
        }
    }
}