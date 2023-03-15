using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PixoVR.Event.Editor
{
    public class ScenarioConverterWindow : EditorWindow
    {
        public const string ScenarioRootPath = "Assets/ScenarioData";
        public static ScenarioConverterWindow instance;
        private ScenariosDataSO _senariosData;
        private StepsData _stepsData;

        [MenuItem("Window/PIXO/Scenario Converter")]
        public static void Open()
        {
            instance = GetWindow(
                                 typeof(ScenarioConverterWindow),
                                 true,
                                 "Scenario Converter"
                                ) as ScenarioConverterWindow;
        }

        private void OnEnable()
        {
            if (_senariosData == null)
            {
                var scenariosDataPath = $"{ScenarioRootPath}/ScenariosData.asset";

                _senariosData =
                    AssetDatabase.LoadAssetAtPath<ScenariosDataSO>($"{ScenarioRootPath}/ScenariosData.asset");

                if (_senariosData == null)
                {
                    Directory.CreateDirectory(scenariosDataPath);
                    _senariosData = ScriptableObject.CreateInstance<ScenariosDataSO>();
                    AssetDatabase.CreateAsset(_senariosData, scenariosDataPath);
                }
            }
        }

        private void OnGUI()
        {
            _stepsData = EditorGUILayout.ObjectField("Source Step Data", _stepsData, typeof(StepsData)) as StepsData;

            if (GUILayout.Button("Convert"))
            {
                AddScenario(_stepsData.name, _stepsData);
            }
        }

        private void AddScenario(string name, StepsData stepsData)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var scenarioPath = $"{ScenarioRootPath}/{name}";

                if (!Directory.Exists(scenarioPath))
                {
                    var scenarioInfoPath = $"{scenarioPath}/{name}ScenarioInfo.asset";
                    var scenarioStepDataPath = $"{scenarioPath}/{name}StepData.asset";
                    var scenarioStepsPath = $"{ScenarioRootPath}/{name}/Steps";

                    if (_senariosData != null)
                    {
                        Directory.CreateDirectory(scenarioPath);
                        Directory.CreateDirectory(scenarioStepsPath);

                        var stepsDataSO = ScriptableObject.CreateInstance<StepsDataSO>();
                        stepsDataSO.listOfSteps = new List<StepItemSO>();
                        for (int i = 0; i < stepsData.listOfSteps.Count; i++)
                        {
                            var stepId = stepsData.listOfSteps[i].stepID;

                            if (!string.IsNullOrEmpty(stepId))
                            {
                                if (!stepsDataSO.listOfSteps.Any(d => d.item.stepID.Equals(stepId)))
                                {
                                    var stepPath = $"{scenarioPath}/Steps/{stepId}.asset";

                                    if (_senariosData != null)
                                    {
                                        var stepItem = ScriptableObject.CreateInstance<StepItemSO>();
                                        stepItem.item.stepID = stepId;

                                        stepItem.item.functionsStep =
                                            new List<StepFunction>(stepsData.listOfSteps[i].functionsStep);

                                        stepItem.item.waitForUserAction = stepsData.listOfSteps[i].waitForUserAction;

                                        stepItem.item.voiceOverIDWrongAction =
                                            stepsData.listOfSteps[i].voiceOverIDWrongAction;

                                        stepItem.item.nextSteps = new List<string>(stepsData.listOfSteps[i].nextSteps);

                                        AssetDatabase.CreateAsset(stepItem, stepPath);

                                        stepsDataSO.listOfSteps.Add(stepItem);
                                    }
                                }
                                else
                                {
                                    EditorUtility.DisplayDialog("Add Step Error", "Step id exist!", "ok");
                                }
                            }
                            else
                            {
                                EditorUtility.DisplayDialog("Add Step Error", "Step id empty!", "ok");
                            }
                        }

                        AssetDatabase.CreateAsset(stepsDataSO, scenarioStepDataPath);

                        var info = ScriptableObject.CreateInstance<ScenarioInfoSO>();
                        info.StepsDataLink = stepsDataSO;
                        AssetDatabase.CreateAsset(info, scenarioInfoPath);

                        _senariosData.listOfScenariosInfo.Add(info);
                        EditorUtility.SetDirty(_senariosData);
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("Add Scenario Error", "Scenario already exist!", "ok");
                }
            }
            else
            {
                EditorUtility.DisplayDialog("Add Scenario Error", "Scenario name is empty", "ok");
            }
        }
    }
}