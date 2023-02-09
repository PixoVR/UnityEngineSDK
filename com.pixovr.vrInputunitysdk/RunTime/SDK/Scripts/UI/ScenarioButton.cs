using PixoVR.Event;
using System;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

namespace PixoVR.Vrinput
{
    [Serializable]
    public class ScenarioButton
    {
        public Scenario Scenario;

        public Button Button;

        public Action<Scenario> ScenarioButtonClicked;

        [SerializeField]
        private TextMeshProUGUI _buttonText;

        public void SubscribeButton()
        {
            Button.onClick.AddListener(OnScenarioButtonClicked);
        }

        public void UnsubscribeButton()
        {
            Button.onClick.RemoveListener(OnScenarioButtonClicked);
        }

        public void ResetTextColor()
        {
            _buttonText.color = Color.black;
        }

        private void OnScenarioButtonClicked()
        {
            _buttonText.color = Color.white;
            ScenarioButtonClicked.Invoke(Scenario);
        }
    }
}
