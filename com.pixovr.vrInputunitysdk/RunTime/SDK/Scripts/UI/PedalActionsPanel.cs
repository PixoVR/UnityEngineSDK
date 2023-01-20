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

        public event Action<PedalAction> ActionButtonClicked;

        public void Init(string headerText, PedalAction[] pedalsActions)
        {
            _panelHeaderText.text = headerText;

            foreach (var actionButton in _actionsButtons)
            {
                actionButton.UnsubscribeButton();
                actionButton.ResetTextColor();
            }

            for (int i = 0; i < pedalsActions.Length; i++)
            {
                _actionsButtons[i].PedalAction = pedalsActions[i];
                _actionsButtons[i].ButtonText.text = pedalsActions[i].Name;
                _actionsButtons[i].SubscribeButton();
                _actionsButtons[i].ButtonClicked += OnActionButtonClicked;
            }
        }

        private void OnActionButtonClicked(PedalAction pedalAction)
        {
            ActionButtonClicked?.Invoke(pedalAction);
        }
    }

    public class PedalAction
    {
        public string Name;
        public ActionState ActionState;
    }

    public enum ActionState
    {
        PUSH_IN,
        RELEASE,
        PARTIALLY_ENGAGE,
        PUMP
    }

    [Serializable]
    class ActionButton
    {
        [HideInInspector] public PedalAction PedalAction;

        [SerializeField] private Button _button;

        public TextMeshProUGUI ButtonText;

        public event Action<PedalAction> ButtonClicked;

        public void SubscribeButton()
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        public void UnsubscribeButton()
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        public void ResetTextColor()
        {
            ButtonText.color = Color.black;
        }

        private void OnButtonClicked()
        {
            ButtonText.color = Color.white;

            ButtonClicked.Invoke(PedalAction);
        }
    }
}