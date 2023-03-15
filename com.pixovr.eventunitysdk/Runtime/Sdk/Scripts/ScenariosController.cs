using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class ScenariosController : MonoBehaviour
    {
        [SerializeField] private ScenariosDataSO scenariosData;

        private Scenario _scenario;

        private void OnEnable()
        {
            EventBetter.Listen(this, (ScenarioSelectedEvent scenarioSelectedEvent) =>
            {
                SaveScenario(scenarioSelectedEvent.Scenario);
            });
        }

        private void OnDisable()
        {
            EventBetter.Unlisten<ScenarioSelectedEvent>(this);
        }

        public void SaveScenario(Scenario scenario)
        {
            _scenario = scenario;

            StatesService.SaveState(new ScenarioState()
            {
                CurrentScenario = _scenario
            });

            var scenarios = scenariosData.GetScenarioInfo(_scenario);

            StatesService.SaveState(scenarios.StepsDataLink);
            StatesService.SaveState(scenarios.QuizData);
            StatesService.SaveState(scenarios.VoiceOverData);
        }
    }

    public class ScenarioSelectedEvent
    {
        public Scenario Scenario { get; set; }
    }
}
