namespace PixoVR.Event
{
    public class ScenarioState
    {
        public Scenario CurrentScenario { get; set; }

        public bool isEvaluation =>
            CurrentScenario == Scenario.EVALUATIONMODE || CurrentScenario == Scenario.EVALUATIONMODE_AUTOMATIC ||
            CurrentScenario == Scenario.EVALUATIONMODE_MANUAL;
    }
}