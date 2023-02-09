using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class SelectTransmisionPanel : MonoBehaviour
    {
        [SerializeField]
        private ScenarioButton [] _scenarioButtons;

        private SceneLoader _sceneLoader;

        private void Start()
        {
            _sceneLoader = ServiceLocator.Resolve<SceneLoader>();
        }

        private void OnEnable()
        {
            foreach (var scenarioButton in _scenarioButtons)
            {
                scenarioButton.SubscribeButton();

                scenarioButton.ScenarioButtonClicked += OnScenarioButtonClicked;
            }
        }

        private void OnDisable()
        {
            foreach (var scenarioButton in _scenarioButtons)
            {
                scenarioButton.ResetTextColor();
                scenarioButton.UnsubscribeButton();

                scenarioButton.ScenarioButtonClicked -= OnScenarioButtonClicked;
            }
        }

        private void OnScenarioButtonClicked(Scenario scenario)
        {
            EventBetter.Raise(new ScenarioSelectedEvent() 
            {
                Scenario = scenario
            });

            _sceneLoader.LoadScene(Scene.Scenario);
        }
    }
}
