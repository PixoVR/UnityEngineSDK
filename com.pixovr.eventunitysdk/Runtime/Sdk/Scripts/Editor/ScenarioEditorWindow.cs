using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PixoVR.Event.Editor
{
    public class ScenarioEditorWindow : EditorWindow
    {
        public const string ScenarioRootPath = "Assets/ScenarioData";
        public const string StepsDirectoryName = "Steps";
        public static ScenarioEditorWindow instance;
        private ScenariosDataSO _senariosData;
        private SerializedObject _selectedScenario;

        private string _lastScenarioName;
        private string _lastStepName;
        private int _lastToggledScenario = -1;
        private Vector2 _stepdataScrollPosition;
        private Vector2 _scenariosScrollPosition;

        [MenuItem("Tools/PIXO/Scenario Editor")]
        public static void Open()
        {
            instance = GetWindow(typeof(ScenarioEditorWindow), true, "Scenario Editor") as ScenarioEditorWindow;
        }

        private void OnDisable()
        {
            _senariosData = null;
            _selectedScenario = null;
            _lastToggledScenario = -1;
            _lastScenarioName = string.Empty;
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
            const float listWidthPercent = 0.4f,
                        listHeightPercent = 0.5f,
                        buttonHeight = 25,
                        defaultPadding = 5,
                        scenarioHeightPercent = 0.8f;

            Rect scenariosListRect = new Rect(
                                              defaultPadding,
                                              defaultPadding,
                                              position.width * listWidthPercent,
                                              position.height * listHeightPercent
                                             );

            EditorGUILayout.BeginHorizontal();

            _scenariosScrollPosition = GUILayout.BeginScrollView(
                                                                 _scenariosScrollPosition,
                                                                 false,
                                                                 true,
                                                                 GUILayout.Width(scenariosListRect.width),
                                                                 GUILayout.Height(scenariosListRect.height)
                                                                );

            for (int i = 0; i < _senariosData.listOfScenariosInfo.Count; i++)
            {
                if (GUILayout.Button(
                                     _senariosData.listOfScenariosInfo[i].name,
                                     GUILayout.Width(scenariosListRect.width - 20),
                                     GUILayout.Height(buttonHeight)
                                    ))
                {
                    ToggleScenario(i);
                }
            }

            GUILayout.EndScrollView();

            _lastScenarioName = GUI.TextField(
                                              new Rect(
                                                       scenariosListRect.max + new Vector2(-250, defaultPadding),
                                                       new Vector2(190, buttonHeight)
                                                      ),
                                              _lastScenarioName
                                             );

            if (GUI.Button(
                           new Rect(
                                    scenariosListRect.max + new Vector2(-50, defaultPadding),
                                    new Vector2(50, buttonHeight)
                                   ),
                           "Add"
                          ))
            {
                AddScenario(_lastScenarioName);
            }

            if (_selectedScenario != null && _selectedScenario.targetObject != null)
            {
                Rect scenarioRect = new Rect(
                                             scenariosListRect.x + scenariosListRect.width + defaultPadding,
                                             defaultPadding,
                                             position.width - scenariosListRect.x - scenariosListRect.width -
                                             2 * defaultPadding,
                                             position.height * scenarioHeightPercent
                                            );

                EditorGUILayout.Space(5);

                _stepdataScrollPosition = GUILayout.BeginScrollView(
                                                                    _stepdataScrollPosition,
                                                                    false,
                                                                    true,
                                                                    GUILayout.Width(scenarioRect.width),
                                                                    GUILayout.Height(scenarioRect.height)
                                                                   );

                var stepList =
                    new SerializedObject(_selectedScenario.FindProperty("StepsDataLink").objectReferenceValue)
                        .FindProperty("listOfSteps");

                for (int i = 0; i < stepList.arraySize; i++)
                {
                    EditorGUILayout.PropertyField(
                                                  stepList.GetArrayElementAtIndex(i),
                                                  new GUIContent(
                                                                 stepList.GetArrayElementAtIndex(i)
                                                                         .objectReferenceValue.name
                                                                ),
                                                  true
                                                 );
                }

                GUILayout.EndScrollView();

                _lastStepName = GUI.TextField(
                                              new Rect(
                                                       scenarioRect.max + new Vector2(-250, defaultPadding),
                                                       new Vector2(190, buttonHeight)
                                                      ),
                                              _lastStepName
                                             );

                if (GUI.Button(
                               new Rect(
                                        scenarioRect.max + new Vector2(-50, defaultPadding),
                                        new Vector2(50, buttonHeight)
                                       ),
                               "Add"
                              ))
                {
                    AddStep(_lastStepName);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void AddStep(string stepId)
        {
            if (!string.IsNullOrEmpty(stepId))
            {
                var stepData = (_selectedScenario.targetObject as ScenarioInfoSO).StepsDataLink;

                var scenarioPath =
                    $"{Path.GetDirectoryName(AssetDatabase.GetAssetPath(_selectedScenario.targetObject))}";

                if (!stepData.listOfSteps.Any(d => d.stepID.Equals(stepId)))
                {
                    var stepPath = $"{scenarioPath}/{StepsDirectoryName}/{stepId}.asset";

                    if (_senariosData != null)
                    {
                        var stepItem = ScriptableObject.CreateInstance<StepItemSO>();
                        stepItem.stepID = stepId;
                        AssetDatabase.CreateAsset(stepItem, stepPath);
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("Add Step Error", "Step id exist!", "ok");
                }
            }
            else
            {
                EditorUtility.DisplayDialog("Add Step Error", "Step id is empty", "ok");
            }

            AssetDatabase.Refresh();
        }

        private void AddScenario(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var scenarioPath = $"{ScenarioRootPath}/{name}";

                if (!Directory.Exists(scenarioPath))
                {
                    var scenarioInfoPath = $"{scenarioPath}/{name}ScenarioInfo.asset";
                    var scenarioStepDataPath = $"{scenarioPath}/{name}StepData.asset";
                    var scenarioStepsPath = $"{ScenarioRootPath}/{name}/{StepsDirectoryName}";

                    if (_senariosData != null)
                    {
                        Directory.CreateDirectory(scenarioPath);
                        Directory.CreateDirectory(scenarioStepsPath);

                        var stepsData = ScriptableObject.CreateInstance<StepsDataSO>();
                        AssetDatabase.CreateAsset(stepsData, scenarioStepDataPath);

                        var info = ScriptableObject.CreateInstance<ScenarioInfoSO>();
                        info.StepsDataLink = stepsData;
                        AssetDatabase.CreateAsset(info, scenarioInfoPath);

                        _senariosData.listOfScenariosInfo.Add(info);
                        EditorUtility.SetDirty(_senariosData);

                        _lastScenarioName = string.Empty;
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

            AssetDatabase.Refresh();
        }

        private void ToggleScenario(int i)
        {
            _selectedScenario = new SerializedObject(_senariosData.listOfScenariosInfo[i]);
        }
    }
}