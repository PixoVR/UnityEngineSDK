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
        [SerializeField]
        private TextMeshProUGUI _panelHeaderText;

        [SerializeField]
        private ActionButton[] _actionsButtons = new ActionButton[3];

        public event Action<PedalAction> ActionButtonClicked;

        public void Init(string headerText, PedalAction[] pedalsActions)
        {
            _panelHeaderText.text = headerText;

            foreach (var actionButton in _actionsButtons)
            {
                actionButton.Button.onClick.RemoveAllListeners();
            }

            for (int i = 0; i < pedalsActions.Length; i++)
            {
                _actionsButtons[i].PedalAction = pedalsActions[i];
                _actionsButtons[i].ButtonText.text = $"{pedalsActions[i]}";
                _actionsButtons[i].Button.onClick.AddListener(delegate {
                    ActionButtonClicked.Invoke(_actionsButtons[i].PedalAction);
                });
            }
        }
    }

    public enum PedalAction
    {
        PushIn,
        Release,
        PartiallyEngage,
        PUMP
    }

    [Serializable]
    class ActionButton
    {
        [HideInInspector]
        public PedalAction PedalAction;

        public Button Button;

        public TextMeshProUGUI ButtonText;
    }
}
