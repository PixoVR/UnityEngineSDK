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

        public event Action<Toggle, string, bool, int> ToggleChanged;

        private void Start()
        {
            toggle = GetComponent<Toggle>();
        }

        private void OnEnable()
        {
            toggle.onValueChanged.AddListener((isToggleSelected) =>
            {
                SetTextColor(isToggleSelected);
                Changed(toggle);
            });
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener((isToggleSelected) => { Changed(toggle); });
        }

        public void Changed(Toggle toggle)
        {
            ToggleChanged?.Invoke(toggle, answerOption.text, isAnswerCorrect, toggleID);
        }

        public void SetSelected(bool isSelected)
        {
            toggle.isOn = isSelected;
            SetTextColor(isSelected);
        }

        public void SetText(string option)
        {
            answerOption.text = option;
        }

        public bool IsCorrect()
        {
            return isAnswerCorrect;
        }

        public void SetCorrectOnNot(bool isCorrect)
        {
            isAnswerCorrect = isCorrect;
        }

        public void ActivateGameObject(bool activate)
        {
            gameObject.SetActive(activate);
        }

        private void SetTextColor(bool isSelected)
        {
            answerOption.color = isSelected ? Color.white : Color.black;

        }
    }
}