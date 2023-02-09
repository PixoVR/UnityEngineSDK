using System;
using PixoVR.Vrinput;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using PixoVR.Apex;
using PixoVR.Apex.XAPI;
using TinCan;

namespace PixoVR.Event
{
    public class QuizDisplay : InteractableClass
    {
        [Space]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private NearWaypoint _nearWaypoint;
        [SerializeField] private bool _useNearWaypoint = false;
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
        [SerializeField] private int currentQuestionIndex;
        [Space]
        [SerializeField] private bool _objectsShouldBeRepaired = false;
        [SerializeField] private bool _correectAnswerShouldBeCleanedForNone = false;
        
        private Quiz currentQuiz;
        private string selectedAnswer;
        private string correctAnswer;
        private InteractableClass itemInQuestion;
        private ItemsEnum itemIdInQuestion;
        private bool isItemBroken;
        private bool IsShouldWaitForEndingVO =  false;

        private bool isSelectedCorrectAnswer;
        private AudioService _audioService;
        private StepManager _stepManager;
        private bool _isAlreadySubscribed = false;
        private bool answerSaved = false;
        [Space]
        public int selectedAnswerOptionID = 5;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
            _stepManager = ServiceLocator.Resolve<StepManager>();
        }

        private void OnEnable()
        {
            var quizData = StatesService.GetState<QuizData>();

            if (quizData != null)
            {
                _quizData = quizData;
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
                }
            }
        }

        private void OnDisable()
        {
            _confirmButton.onClick.RemoveListener(OnConfirmButtonClick);
        }

        private void OnConfirmButtonClick()
        {
            if (selectedAnswerOptionID == 5) return;
            PlayVoiceOverOrSFXOnContinue();
            OnConfirmButtonAfterPlayMusic();
        }

        private void OnConfirmButtonAfterPlayMusic()
        {
            _confirmButton.interactable = false;

            var questionInformation = currentQuiz.Questions[currentQuestionIndex];

            var apexSessionState = StatesService.GetState<ApexSessionState>(true);

            if (!IsLastQuestion())
            {
                if (!answerSaved)
                {
                    answerSaved = true;

                    questionInformation.SetSelectedAnswer(selectedAnswer);
                }


                if (isSelectedCorrectAnswer)
                {
                    if (itemIdInQuestion != ItemsEnum.NONE)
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
                    answerSaved = false;
                    currentQuestionIndex += 1;
                    SetQuestionInformation();
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
            }

            else
            {
                if (!answerSaved)
                {
                    answerSaved = true;
                    questionInformation.SetSelectedAnswer(selectedAnswer);
                }

                if (isSelectedCorrectAnswer)
                {
                    if (itemIdInQuestion != ItemsEnum.NONE)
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
                    answerSaved = false;

                    if (!IsShouldWaitForEndingVO)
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
                var contextExtension = new Extension();
                contextExtension.AddSimple("CompletedSessionTime", $"{DateTime.UtcNow}");

                var customSessionStatement = new Statement();

                var extension = new Extension();

                Verb sessionVerb = new Verb();
                sessionVerb.id = ApexVerbs.SESSION_EVENT;
                sessionVerb.display = new LanguageMap();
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

            selectedAnswerOptionID = 5;
        }

        private bool IsLastQuestion()
        {
            return currentQuestionIndex == currentQuiz.Questions.Count - 1;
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
            if(_stepManager == null)
                _stepManager = ServiceLocator.Resolve<StepManager>();
            
            _stepManager.GetGameObjectByID(itemId).RepairElement();
        }
        
        private void SetInspectedMark(ItemsEnum itemId)
        {
            if(_stepManager == null)
                _stepManager = ServiceLocator.Resolve<StepManager>();
                
            _stepManager.GetGameObjectByID(itemId).SetInspected();
        }

        private void SetQuestionInformation()
        {
            _confirmButton.interactable = false;
            SetQuestionText(currentQuiz.Questions[currentQuestionIndex].Question);
            SetAnswersOptions(currentQuiz.Questions[currentQuestionIndex]);
        }

        private void SetAnswersOptions(QuestionInformation questionInformation)
        {
            var optionsAnswers = questionInformation.OptionsAnswers;
            itemIdInQuestion = questionInformation.BreakableObjectID;
            var VO_Description = questionInformation.VO_ID_DescriptionForAnswer;
            if (VO_Description != String.Empty)
            {
                PlayVoiceOver(VO_Description);
            }

            isItemBroken = false;
            if (itemIdInQuestion != ItemsEnum.NONE)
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
                    _answerOptions[i].SetSelected(false);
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
                currentQuiz.Questions[currentQuestionIndex].SetCorrectAnswer(answers[answer]);
                _answerOptions[answer].SetCorrectOnNot(true);
            }
        }

        private void PlayVoiceOver(string idVo, bool isVoMustFinished = false)
        {
            if (isVoMustFinished)
            {
                IsShouldWaitForEndingVO = true;
                _canvasGroup.interactable = false;
                _confirmButton.interactable = false;
                _audioService.RepeatableAudioStopped += Hide;
            }
            else
            {
                IsShouldWaitForEndingVO = false;
            }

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

        private void PlayVoiceOverOrSFXOnContinue()
        {
            if (_audioService == null)
            {
                _audioService = ServiceLocator.Resolve<AudioService>();
            }

            _audioService.StopPlaying();
            _audioService.StopAllVoiceOvers();

            QuestionInformation questionInformation = currentQuiz.Questions[currentQuestionIndex];
            if (itemInQuestion == null || (itemIdInQuestion == ItemsEnum.NONE && _correectAnswerShouldBeCleanedForNone))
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
                if (isItemBroken)
                {
                    if (isSelectedCorrectAnswer)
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
                    if (isSelectedCorrectAnswer)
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
            IsShouldWaitForEndingVO = false;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
            
            _audioService.RepeatableAudioStopped -= Hide;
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
            currentQuestionIndex = 0;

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
            if (state && _useNearWaypoint)
            {
                _nearWaypoint.CheckNearestPoint();
            }
        }
    }
}