using System.Collections.Generic;
using PicoVR.Event;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace PixoVR.Vrinput.Widget
{

    public class QuizDisplay : MonoBehaviour
    {
        [SerializeField] private QuizData _quizData;
        [SerializeField] private AudioClip sfxCorrectAnswer;
        [SerializeField] private AudioClip sfxIncorrectAnswer;

        [SerializeField] private Toggle _confirmButton;
        [SerializeField] private Toggle noButton;
        [SerializeField] private TMP_Text yesText;
        [SerializeField] private TMP_Text noText;
        [SerializeField] protected TMP_Text titleText;
        [SerializeField] protected TMP_Text infoText;
        [SerializeField] private TMP_Text singleText;
        [SerializeField] protected Toggle[] buttons;
        private Color32 normal = new Color32(230, 144, 18, 255); //orange
        private Color32 selected = new Color32(149, 205, 6, 255); //green

        private Color32 normalCurrent = new Color32(230, 100, 18, 255); //orange
        private Color32 selectedCurrent = new Color32(112, 156, 0, 255); //green

        private UnityEvent onYesClick = new UnityEvent();
        private UnityEvent onNoClick = new UnityEvent();
        [SerializeField] bool multiple;

        
        private Quiz currentQuiz;
        private int currentQuestion;
        private InteractableClass itemInQuestion;
        private ItemsEnum  itemIdInQuestion;
        private bool isItemBroken;

        public Toggle[] Buttons
        {
            get => buttons;
            set => buttons = value;
        }

        protected void Awake()
        {
            //   ToggleAutoListener buttonYesAutoListener = new ToggleAutoListener(yesButton, OnYesButtonClick);
            //   ToggleAutoListener buttonNoAutoListener = new ToggleAutoListener(noButton, OnNoButtonClick);
            //   buttonYesAutoListener.Subscribe();
            //   buttonNoAutoListener.Subscribe();

            for (int i = 0; i < buttons.Length; i++)
            {
                Toggle btn;
                btn = buttons[i];
                buttons[i].onValueChanged.AddListener((value) => { ColorOnClick(btn, value); });
            }

            if (multiple)
            {
                SetMultyMode();
            }

        }

        public void StartQuiz(string quizID)
        {
            currentQuiz = _quizData.GetQuizItem(quizID);
            SetQuestionText(currentQuiz.Questions[0].Question);
            SetAnswersOptions(currentQuiz.Questions[0].OptionsAnswers);
        
        }

        private void SetAnswersOptions(List<string> optionsAnswers)
        {
            // foreach (var VARIABLE in optionsAnswers)
            // {
            //     
            // }
        }

        public void SetQuestionText(string question)
        {
            titleText.SetText(question);
        }

        public void PlayVoiceOverOrSFXOnContinue()
        {
            // AnswerToggle[] selectedAnswer = 
            QuestionInformation question = currentQuiz.Questions[currentQuestion];
            if (itemInQuestion == null || itemIdInQuestion == ItemsEnum.None)
            {
                if (true /*selectedAnswer.isCorrect*/)   //TODO
                {
                    if (question.VO_ID_RightAnswer_NotBroken != "")
                    {
                        // Play(sfxCorrectAnswer)
                    }
                    else
                    {
                        // Play(question.VO_ID_RightAnswer_NotBroken)
                    }
                }
                else
                {
                    if (question.VO_ID_Incorrect_NotBroken != "")
                    {
                        // Play(sfxIncorrectAnswer)
                    }
                    else
                    {
                        // Play(question.VO_ID_Incorrect_NotBroken)
                    }
                }
            }
            else
            {
                if (isItemBroken)
                {
                    if (true /*selectedAnswer.isCorrect*/) //TODO
                    {
                        if (question.VO_ID_RightAnswerBroken != "")
                        {
                            // Play(sfxCorrectAnswer)
                        }
                        else
                        {
                            // Play(question.VO_ID_RightAnswerBroken)
                        }
                    }
                    else
                    {
                        if (question.VO_ID_Incorrect_Broken != "")
                        {
                            // Play(sfxIncorrectAnswer)
                        }
                        else
                        {
                            // Play(question.VO_ID_Incorrect_Broken)
                        }
                    }
                }
            }
        }
        
        public void SetMultyMode() //bool isMulty)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                //if (isMulty)
                buttons[i].group = null;
            }

            singleText.text = "(Select a multiple options)";
        }

        protected void ColorOnClick(Toggle _toggle, bool state)
        {
            // Debug.Log("toggle "+_toggle + " " + state);
            ColorBlock cb = _toggle.colors;
            cb.normalColor = ((_toggle.isOn) ? selected : normal);
            cb.selectedColor = ((_toggle.isOn) ? selectedCurrent : normalCurrent);
            cb.highlightedColor = ((_toggle.isOn) ? selected : normal);
            _toggle.colors = cb;
            //  AudioController.Instance.Play(SoundFX.UI_Select);
            return;
        }

        public QuizDisplay Title(string locText)
        {
            titleText.text = locText;
            return this;
        }

        public QuizDisplay InfoText(string locText)
        {
            infoText.text = locText;
            return this;
        }

        protected void OnYesButtonClick(bool state)
        {
            /*   AudioController.Instance.Play(yesFx);
               onYesClick.SafeInvoke();*/
            Hide();
        }

        public void Hide()
        {
        }

        public QuizDisplay SetupYesNoHandler(UnityEvent onYesClick, UnityEvent onNoClick)
        {
            this.onYesClick = onYesClick;
            this.onNoClick = onNoClick;
            return this;
        }

        public QuizDisplay YesText(string locText)
        {
            yesText.text = locText;
            return this;
        }

        public QuizDisplay NoText(string locText)
        {
            noText.text = locText;
            return this;
        }
        
    }
}

