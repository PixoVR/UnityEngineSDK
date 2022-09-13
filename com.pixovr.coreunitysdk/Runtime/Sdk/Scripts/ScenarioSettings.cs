using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Scenario", menuName = "CreateScenario")]
public class Scenario : ScriptableObject
{
    public enum ScenarioType
    {
        ControlTest = 0,
        PracticeMode,
        EvaluationMode
    }

    public ScenarioType scenarioType;
    public int totalScore;
    public List<string> FailedStepsLog;
    
}