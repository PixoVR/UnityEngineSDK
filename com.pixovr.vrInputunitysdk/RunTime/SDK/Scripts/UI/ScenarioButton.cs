using PixoVR.Event;
using System;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    [Serializable]
    public class ScenarioButton
    {
        public Scenario Scenario;

        public Button Button;

        public Action<Scenario> ScenarioButtonClicked;

        public void SubscribeButton()
        {
            Button.onClick.AddListener(OnScenarioButtonClicked);
        }

        public void UnsubscribeButton()
        {
            Button.onClick.RemoveListener(OnScenarioButtonClicked);
        }

        private void OnScenarioButtonClicked()
        {
            ScenarioButtonClicked.Invoke(Scenario);
        }
    }
}
