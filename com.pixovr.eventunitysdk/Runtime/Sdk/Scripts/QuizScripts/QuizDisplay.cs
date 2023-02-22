using System;
using System.Collections.Generic;
using PixoVR.Vrinput;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using PixoVR.Apex;
using PixoVR.Apex.XAPI;
using Scripts.UI.UIPositioningSystem;
using TinCan;

namespace PixoVR.Event
{
    public class QuizDisplay : InteractableClass
    {
        [Space]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private NearWaypoint _nearWaypoint;
        [SerializeField] private QuizData _quizData;
        [SerializeField] private TMP_Text _questionText;
        [SerializeField] private AnswerOption[] _answerOptions;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private TMP_Text _confirmText;
        [SerializeField] private TMP_Text singleText;
        [SerializeField] private AudioClip sfxCorrectAnswer;
        [SerializeField] private AudioClip sfxIncorrectAnswer;
        [SerializeField] private AudioClip sfxFixBrokenItem;
        [SerializeField] private AudioClip sfxClick;
        [SerializeField] private List<VisibilityControlPoint> _visibilityControlPoints;

        [SerializeField] private int currentQuestionIndex;
        [Space]
        [SerializeField] private bool _objectsShouldBeRepaired = false;
        [SerializeField] private bool _correectAnswerShouldBeCleanedForNone = false;
        [SerializeField] private bool _useNearWaypoint = false;

        private Quiz _currentQuiz;
        private string _selectedAnswer;
        private InteractableClass _itemInQuestion;
        private ItemsEnum _itemIdInQuestion;
        private bool _isItemBroken;
        private bool _isShouldWaitForEndingVO = false;

        private bool _isSelectedCorrectAnswer;
        private bool _isAnswerSaved = false;
        [Space]
        public int _selectedAnswerOptionID;

        private AudioService _audioService;
        private StepManager _stepManager;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
            _stepManager = ServiceLocator.Resolve<StepManager>();
            _quizData = StatesService.GetState<QuizData>();

            ClearAnswersHistory();
            _visibilityControlPoints?.ForEach(x => x.SetActive(false));

        }

        private void SubscribeOnToggles()
        {
            for (int i = 0; i < _answerOptions.Length; i++)
            {
                _answerOptions[i].ToggleSelected += OnToggleSelected;
                _answerOptions[i].toggleID = i;
            }
        }

        private void UnsubscribeOnToggles()
        {
            for (int i = 0; i < _answerOptions.Length; i++)
            {
                _answerOptions[i].ToggleSelected -= OnToggleSelected;
            }
        }

        private void ClearAnswersHistory()
        {
            foreach (var quiz in _quizData.ListOfQuizzes)
            {
                foreach (var question in quiz.Questions)
                {
                    question.ClearAnswers();
                }
            }
        }

        private void OnConfirmButtonClick()
        {
            PlayAudio();
            UpdateStepManager();
        }

        private void UpdateStepManager()
        {
            _confirmButton.interactable = false;

            var questionInformation = _currentQuiz.Questions[currentQuestionIndex];

            var apexSessionState = StatesService.GetState<ApexSessionState>(true);

            if (!IsLastQuestion())
            {
                if (!_isAnswerSaved)
                {
                    _isAnswerSaved = true;
                    questionInformation.SetSelectedAnswer(_selectedAnswer);
                }

                if (_isSelectedCorrectAnswer)
                {
                    if (_itemIdInQuestion != ItemsEnum.NONE)
                    {
                        if (_objectsShouldBeRepaired)
                        {
                            RepairObject(questionInformation.BreakableObjectID);
                        }
                        else
                        {
                            SetInspectedMark(questionInformation.BreakableObjectID);
                        }
                    }

                    _isAnswerSaved = false;
                    currentQuestionIndex++;

                    SetQuestionInformation();
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
            }

            else
            {
                if (!_isAnswerSaved)
                {
                    _isAnswerSaved = true;
                    questionInformation.SetSelectedAnswer(_selectedAnswer);
                }

                if (_isSelectedCorrectAnswer)
                {
                    if (_itemIdInQuestion != ItemsEnum.NONE)
                    {
                        if (_objectsShouldBeRepaired)
                        {
                            RepairObject(questionInformation.BreakableObjectID);
                        }

                        else
                        {
                            SetInspectedMark(questionInformation.BreakableObjectID);
                        }
                    }

                    _isAnswerSaved = false;

                    if (!_isShouldWaitForEndingVO)
                    {
                        Hide();
                    }
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
            }

            if (apexSessionState.IsLoggedIn)
            {
                SendApexEvents(questionInformation);
            }
        }

        private static void SendApexEvents(QuestionInformation questionInformation)
        {
            var customSessionStatement = new Statement();

            var extension = new Extension();

            Verb sessionVerb = new Verb
            {
                id = ApexVerbs.SESSION_EVENT,
                display = new LanguageMap()
            };

            sessionVerb.display.Add("en", "Custom Session Event");

            customSessionStatement.verb = sessionVerb;
            customSessionStatement.context = new Context();

            extension.AddSimple("Time", $"{DateTime.UtcNow}");
            extension.AddSimple("Question", $"{questionInformation.Question}");
            extension.AddSimple("Correct Answer", $"{questionInformation.GetCorrectAnswer()}");
            extension.AddSimple("Given Answer", $"{questionInformation.GetSelectedAnswer()}");
            extension.AddSimple("Earned Score", $"{questionInformation.GetEarnedScoring()}");
            extension.AddSimple("Max Score", $"{questionInformation.Scoring}");

            customSessionStatement.context.extensions = new Extensions(extension.ToJObject());

            ApexSystem.SendSessionEvent(customSessionStatement);
        }

        private bool IsLastQuestion()
        {
            return currentQuestionIndex == _currentQuiz.Questions.Count - 1;
        }

        private void OnToggleSelected(string selectedAnswer, bool isCorrect, int optionID)
        {
            _audioService.PlayFX(sfxClick);
            _selectedAnswer = selectedAnswer;
            _isSelectedCorrectAnswer = isCorrect;
            _confirmButton.interactable = true;
            
            if (_selectedAnswerOptionID == optionID) return;

            if (_selectedAnswerOptionID < _answerOptions.Length)
            {
                _answerOptions[_selectedAnswerOptionID].SetSelected(false);
            }

            _selectedAnswerOptionID = optionID;
        }

        private void RepairObject(ItemsEnum itemId)
        {
            _stepManager.GetGameObjectByID(itemId).RepairElement();
        }

        private void SetInspectedMark(ItemsEnum itemId)
        {
            _stepManager.GetGameObjectByID(itemId).SetInspected();
        }

        private void SetQuestionInformation()
        {
            _confirmButton.interactable = false;
            SetQuestionText(_currentQuiz.Questions[currentQuestionIndex].Question);
            SetAnswersOptions(_currentQuiz.Questions[currentQuestionIndex]);
        }

        private void SetAnswersOptions(QuestionInformation questionInformation)
        {
            var optionsAnswers = questionInformation.OptionsAnswers;
            _itemIdInQuestion = questionInformation.BreakableObjectID;
            var VO_Description = questionInformation.VO_ID_DescriptionForAnswer;
            if (VO_Description != string.Empty)
            {
                PlayVoiceOver(VO_Description);
            }

            _isItemBroken = false;

            if (_itemIdInQuestion != ItemsEnum.NONE)
            {
                _itemInQuestion = _stepManager.GetGameObjectByID(_itemIdInQuestion);
                _isItemBroken = _itemInQuestion.IsBroken;
            }

            var correctAnswers = _isItemBroken
                ? questionInformation.CorrectAnswerID_Broken
                : questionInformation.CorrectAnswerID_IfNotBroken;

            for (int i = 0; i < _answerOptions.Length; i++)
            {
                _answerOptions[i].gameObject.SetActive(true);

                if (i < optionsAnswers.Count)
                {
                    _answerOptions[i].SetSelected(false);
                    _answerOptions[i].SetText(optionsAnswers[i]);
                    _answerOptions[i].SetCorrectnes(false);
                }

                else
                {
                    _answerOptions[i].gameObject.SetActive(false);
                }
            }

            foreach (var answer in correctAnswers)
            {
                var answers = questionInformation.OptionsAnswers;
                _currentQuiz.Questions[currentQuestionIndex].SetCorrectAnswer(answers[answer]);
                _answerOptions[answer].SetCorrectnes(true);
            }
        }

        private void PlayVoiceOver(string idVo, bool isVoMustFinished = false)
        {
            if (isVoMustFinished)
            {
                _isShouldWaitForEndingVO = true;
                _canvasGroup.interactable = false;
                _confirmButton.interactable = false;
                _audioService.RepeatableAudioStopped += Hide;
            }
            else
            {
                _isShouldWaitForEndingVO = false;
            }

            //TODO MOVE TO SCENARIO

            var voiceOverData = _audioService.GetOverOverData(idVo);

            var guideModeState = StatesService.GetState<GuideModeState>();

            if (!guideModeState.IsModeActive)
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

        private void PlayAudio()
        {
            _audioService.StopPlaying();
            _audioService.StopAllVoiceOvers();

            var questionInformation = _currentQuiz.Questions[currentQuestionIndex];

            if (_itemInQuestion == null || (_itemIdInQuestion == ItemsEnum.NONE && _correectAnswerShouldBeCleanedForNone))
            {
                if (_isSelectedCorrectAnswer)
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
                        PlayVoiceOver(questionInformation.VO_ID_RightAnswer_NotBroken, true);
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
                        PlayVoiceOver(questionInformation.VO_ID_Incorrect_NotBroken);
                    }
                }
            }
            else
            {
                if (_isItemBroken)
                {
                    if (_isSelectedCorrectAnswer)
                    {
                        if (questionInformation.VO_ID_RightAnswerBroken == string.Empty)
                        {
                            _audioService.PlayFX(sfxCorrectAnswer);
                            if (_objectsShouldBeRepaired)
                            {
                                _audioService.PlayFX(sfxFixBrokenItem);
                            }
                        }
                        else
                        {
                            PlayVoiceOver(questionInformation.VO_ID_RightAnswerBroken, true);
                            if (_objectsShouldBeRepaired)
                            {
                                _audioService.PlayFX(sfxFixBrokenItem);
                            }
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
                            PlayVoiceOver(questionInformation.VO_ID_Incorrect_Broken);
                        }
                    }
                }
                else
                {
                    if (_isSelectedCorrectAnswer)
                    {
                        if (questionInformation.VO_ID_RightAnswer_NotBroken == string.Empty)
                        {
                            _audioService.PlayFX(sfxCorrectAnswer);
                        }
                        else
                        {
                            PlayVoiceOver(questionInformation.VO_ID_RightAnswer_NotBroken, true);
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
                            PlayVoiceOver(questionInformation.VO_ID_Incorrect_NotBroken);
                        }
                    }
                }
            }
        }

        private void Hide()
        {
            _isShouldWaitForEndingVO = false;

            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });

            _audioService.RepeatableAudioStopped -= Hide;
            _confirmButton.interactable = false;

            Interactive(false);
            _visibilityControlPoints?.ForEach(x => x.SetActive(false));
        }

        public override void OpenInspectionMenu(string quizID)
        {
            _confirmButton.interactable = false;
            Interactive(true);
            currentQuestionIndex = 0;

            _currentQuiz = _quizData.GetQuizItem(quizID);

            var firstQuestion = _currentQuiz.Questions[0];

            SetQuestionText(firstQuestion.Question);
            SetAnswersOptions(firstQuestion);
        }


        public override void Interactive(bool isInteractive)
        {
            IsActive = isInteractive;
            _canvasGroup.alpha = isInteractive ? 1 : 0;
            _canvasGroup.blocksRaycasts = isInteractive;
            _canvasGroup.interactable = isInteractive;

            _visibilityControlPoints?.ForEach(x => x.SetActive(isInteractive));

            if (isInteractive)
            {
                SubscribeOnToggles();

                _confirmButton.onClick.AddListener(OnConfirmButtonClick);

            }

            else
            {
                UnsubscribeOnToggles();

                _confirmButton.onClick.RemoveListener(OnConfirmButtonClick);
            }

            if (isInteractive && _useNearWaypoint)
            {
                _nearWaypoint.CheckNearestPoint();
            }
        }
    }
}