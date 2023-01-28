using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class PedalActionsPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _panelHeaderText;

        [SerializeField] private ActionButton[] _actionsButtons = new ActionButton[3];

        public event Action<PedalStates> ActionButtonClicked;

        public void Init(string headerText, PedalStates[] pedalsActions, PedalState activePedalState)
        {
            _panelHeaderText.text = headerText;

            foreach (var actionButton in _actionsButtons)
            {
                actionButton.UnsubscribeButton();
                actionButton.SetButtonActive(false);
            }

            for (int i = 0; i < pedalsActions.Length; i++)
            {
                _actionsButtons[i].PedalStates = pedalsActions[i];
                _actionsButtons[i].ButtonText.text = pedalsActions[i].Name;
                _actionsButtons[i].SetButtonActive(pedalsActions[i].PedalState == activePedalState);
                _actionsButtons[i].SubscribeButton();
                _actionsButtons[i].ButtonClicked += OnActionButtonClicked;
            }
        }

        private void OnActionButtonClicked(PedalStates pedalStates)
        {
            ActionButtonClicked?.Invoke(pedalStates);
        }
    }

    [Serializable]
    class ActionButton
    {
        [HideInInspector] public PedalStates PedalStates;

        [SerializeField] private Button _button;

        public TextMeshProUGUI ButtonText;

        public event Action<PedalStates> ButtonClicked;

        public void SetButtonActive(bool isActive)
        {
            ButtonText.color = isActive ? Color.white : Color.black; 
        }

        public void SubscribeButton()
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        public void UnsubscribeButton()
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        private void OnButtonClicked()
        {
            SetButtonActive(true);
            ButtonClicked.Invoke(PedalStates);
        }
    }
}