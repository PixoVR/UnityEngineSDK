using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class AnswerOption : MonoBehaviour
    {
        [SerializeField] private TMP_Text answerOption;
        [SerializeField] private Toggle toggle;
        [SerializeField] private bool isAnswerCorrect;
        public int toggleID;

        public event Action<string, bool, int> ToggleSelected;

        private bool _isSelected;
        
        private void Start()
        {
            toggle = GetComponent<Toggle>();
        }

        private void OnEnable()
        {
            toggle.onValueChanged.AddListener(OnToggleSelected);
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener(OnToggleSelected);
        }

        private void OnToggleSelected(bool isSelected)
        {
            if (!_isSelected)
            {
                _isSelected = isSelected;
                SetTextColor(isSelected);
                ToggleSelected?.Invoke(answerOption.text, isAnswerCorrect, toggleID);
            }
            else
            {
                toggle.SetIsOnWithoutNotify(true);
            }
        }

        public void SetSelected(bool isSelected)
        {
            _isSelected = isSelected;
            toggle.SetIsOnWithoutNotify(isSelected);
            SetTextColor(isSelected);
        }

        public void SetText(string option)
        {
            answerOption.text = option;
        }

        public void SetCorrectnes(bool isCorrect)
        {
            isAnswerCorrect = isCorrect;
        }

        private void SetTextColor(bool isSelected)
        {
            answerOption.color = isSelected ? Color.white : Color.black;
        }
    }
}