namespace PixoVR.Event
{
    public class ScenarioState
    {
        public Scenario CurrentScenario { get; set; }

        public bool IsEvaluation =>
            CurrentScenario == Scenario.EVALUATIONMODE || CurrentScenario == Scenario.EVALUATIONMODE_AUTOMATIC ||
            CurrentScenario == Scenario.EVALUATIONMODE_MANUAL ||
            CurrentScenario == Scenario.EVALUATIONMODE_MANUAL_WHEEL_LOCK ||
            CurrentScenario == Scenario.EVALUATIONMODE_AUTOMATIC_WHEEL_LOCK;

        public bool IsPracticeMode =>
            CurrentScenario == Scenario.PRACTICEMODE || CurrentScenario == Scenario.PRACTICEMODE_AUTOMATIC ||
            CurrentScenario == Scenario.PRACTICEMODE_MANUAL ||
            CurrentScenario == Scenario.PRACTICEMODE_MANUAL_WHEEL_LOCK
            || CurrentScenario == Scenario.PRACTICEMODE_AUTOMATIC_WHEEL_LOCK;

        public bool IsControlTestMode =>
            CurrentScenario == Scenario.CONTROLTEST ||
            CurrentScenario == Scenario.CONTROLTEST_MANUAL ||
            CurrentScenario == Scenario.CONTROLTEST_AUTOMATIC;
        
        public bool IsAutomatic => 
            CurrentScenario == Scenario.PRACTICEMODE_AUTOMATIC ||
            CurrentScenario == Scenario.PRACTICEMODE_AUTOMATIC_WHEEL_LOCK ||
            CurrentScenario == Scenario.EVALUATIONMODE_AUTOMATIC ||
            CurrentScenario == Scenario.EVALUATIONMODE_AUTOMATIC_WHEEL_LOCK || 
            CurrentScenario == Scenario.CONTROLTEST_AUTOMATIC;
        
        public bool IsManual => 
            CurrentScenario == Scenario.PRACTICEMODE_MANUAL ||
            CurrentScenario == Scenario.PRACTICEMODE_MANUAL_WHEEL_LOCK ||
            CurrentScenario == Scenario.EVALUATIONMODE_MANUAL ||
            CurrentScenario == Scenario.EVALUATIONMODE_MANUAL_WHEEL_LOCK || 
            CurrentScenario == Scenario.CONTROLTEST_MANUAL;

        public bool IsOptional => 
            CurrentScenario == Scenario.EVALUATIONMODE_MANUAL_WHEEL_LOCK ||
            CurrentScenario == Scenario.EVALUATIONMODE_AUTOMATIC_WHEEL_LOCK ||
            CurrentScenario == Scenario.PRACTICEMODE_MANUAL_WHEEL_LOCK ||
            CurrentScenario == Scenario.PRACTICEMODE_AUTOMATIC_WHEEL_LOCK; 
    }
}