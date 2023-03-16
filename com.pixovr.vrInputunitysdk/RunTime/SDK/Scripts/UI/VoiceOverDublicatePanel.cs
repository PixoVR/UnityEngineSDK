using System;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class VoiceOverDublicatePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _voiceOverText;
    [SerializeField] private Image _soundButtonImage;
    [SerializeField] private Button _soundButton;
    [SerializeField] private Sprite _enabledSoundSprite;
    [SerializeField] private Sprite _disabledSoundSprite;
    [SerializeField] private CanvasGroup _root;
    [Tooltip("Use this parameter to control text update frequency")]
    [SerializeField] private float _speechSpeedModifier = 1;

    private bool _isSoundEnabled = true;

    private const int CharactersLimit = 70;
    private const int _wordsPerMinuteAvarageSpeed = 170;

    private AudioService _audioService;
    private Coroutine _playTextAnimationCoroutine;

    private void Start()
    {
        _audioService = ServiceLocator.Resolve<AudioService>();
    }

    private void OnEnable()
    {
        var scenarioState = StatesService.GetState<ScenarioState>();
        if (scenarioState.CurrentScenario == Scenario.EVALUATIONMODE) return;
        
        EventBetter.Listen(this, (GuideVoiceOverPlayEvent guideVoiceOverPlayEvent) =>
        {
            var voiceOverData = StatesService.GetState<VoiceOverData>().GetDataVO(guideVoiceOverPlayEvent.VoiceOverName);

            if (voiceOverData == null) return;

            UpdateText(voiceOverData.voiceOverText);
        });

        _soundButton.onClick.AddListener(OnSoundButtonClicked);
    }

    private void OnDisable()
    {
        _soundButton.onClick.RemoveListener(OnSoundButtonClicked);

        EventBetter.Unlisten<GuideVoiceOverPlayEvent>(this);
    }

    public void Show()
    {
        _root.alpha = 1.0f;
        _root.interactable = true;
        _root.blocksRaycasts = true;
    }

    public void Hide()
    {
        _root.alpha = 0f;
        _root.blocksRaycasts = false;
        _root.interactable = false;
    }

    public void UpdateText(string text, float textUpdateDelay = 5)
    {
        _voiceOverText.text = string.Empty;

        text = text.Trim(' ').TrimEnd('.');
        var sentences = text.Split('.').ToList();
        List<List<string>> wordsInSentences = new List<List<string>>();
        foreach (var sentence in sentences)
        {
            wordsInSentences.Add(sentence.Trim(' ').Split(' ').ToList());
        }

        if(_playTextAnimationCoroutine != null)
        {
            StopCoroutine(_playTextAnimationCoroutine);
        }

        _playTextAnimationCoroutine = StartCoroutine(PlayTextShowingAnimation(wordsInSentences, textUpdateDelay));
    }

    private IEnumerator PlayTextShowingAnimation(List<List<string>> wordsInSentences, float textUpdateDelay)
    {
        int currentSentence = 0;
        int currentWord = 0;
        
        while (currentSentence < wordsInSentences.Count)
        {
            int wordsAdded = 0;
            _voiceOverText.text = string.Empty;
            StringBuilder builder = new StringBuilder();

            for (int i = currentSentence; i < wordsInSentences.Count; i++)
            {
                for (int j = currentWord; j < wordsInSentences[i].Count; j++)
                {
                    string word = wordsInSentences[i][currentWord];
                    
                    //first word of the next sentence should not be left on the previous screen
                    if (currentWord == 0 && (builder.Length + word.Length) >= CharactersLimit)
                    {
                        break;
                    }

                    builder.Append(word);
                    wordsAdded++;
                    builder.Append(currentWord == wordsInSentences[i].Count - 1 ? ". " : " ");
                    currentWord++;
                    
                    //last word of the current sentence should not be moved to the next screen
                    if (builder.Length >= CharactersLimit && currentWord < wordsInSentences[i].Count - 1)
                    {
                        break;
                    }
                }

                if (currentWord == wordsInSentences[i].Count)
                {
                    currentWord = 0;
                    currentSentence++;
                }
                else
                {
                    break;
                }
            }
            
            _voiceOverText.text = builder.ToString();
            
            //use average human speech speed (in words per minute) to calculate approximate delay
            float delay = (float)wordsAdded / _wordsPerMinuteAvarageSpeed / _speechSpeedModifier;
            yield return new WaitForSeconds(delay * 60);
        }
    }

    private void OnSoundButtonClicked()
    {
        _isSoundEnabled = !_isSoundEnabled;

        if (_isSoundEnabled)
        {
            _soundButtonImage.sprite = _enabledSoundSprite;

            _audioService.SetRepeatableSoundVolume(1);
        }

        else
        {
            _soundButtonImage.sprite = _disabledSoundSprite;

            _audioService.SetRepeatableSoundVolume(0.01f);
        }
    }

    #region Test

    [ContextMenu("TestVoiceOverTextAnimation")]
    public void TestVoiceOverTextAnimation()
    {
        string testText =
            "Welcome to Pre-Trip Vehicle Inspection: Lights evaluation. There will be no guided narration or feedback during this mode, but you'll be notified at the end of your inspection if you made any mistakes along the way. Take a look behind you. When you're finished, select the Finish Inspection button with your laser pointer to submit your inspection. You may restart this training at any time by selecting the Restart button. Enter the cab to begin your evaluation.  ";
        UpdateText(testText);
    }

    #endregion
}
