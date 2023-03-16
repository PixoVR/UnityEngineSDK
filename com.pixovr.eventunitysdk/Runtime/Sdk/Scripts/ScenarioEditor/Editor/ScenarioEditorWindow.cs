using System.IO;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace PixoVR.Event.Editor
{
    public class ScenarioEditorWindow : OdinMenuEditorWindow
    {
        public const string ScenarioRootPath = "Assets/ScenarioData";
        public const string StepsDirectoryName = "Steps";
        private ScenariosDataSO _senariosData;

        private string _lastScenarioName;

        private OdinMenuTree _tree;

        [MenuItem("Window/PIXO/Scenario Editor")]
        public static void Open()
        {
            GetWindow(typeof(ScenarioEditorWindow), false, "Scenario Editor");
        }

        protected override void OnDisable()
        {
            base.OnEnable();
            _senariosData = null;
            _lastScenarioName = string.Empty;
        }

        protected override void OnEnable()
        {
            _tree = new OdinMenuTree();

            base.OnEnable();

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

                for (int i = 0; i < _senariosData.listOfScenariosInfo.Count; i++)
                {
                    _tree.Add(_senariosData.listOfScenariosInfo[i].name, _senariosData.listOfScenariosInfo[i]);
                }

                _tree.Selection.SupportsMultiSelect = false;
            }
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            return _tree;
        }

        protected override void OnGUI()
        {
            base.OnGUI();

            EditorGUILayout.BeginHorizontal();

            _lastScenarioName = GUILayout.TextField(_lastScenarioName, GUILayout.Width(150));

            if (GUILayout.Button("Add", GUILayout.Width(50)))
            {
                AddScenario(_lastScenarioName);
            }

            EditorGUILayout.EndHorizontal();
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

                        _tree.Add(
                                  _senariosData.listOfScenariosInfo[_senariosData.listOfScenariosInfo.Count - 1].name,
                                  _senariosData.listOfScenariosInfo[_senariosData.listOfScenariosInfo.Count - 1]
                                 );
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
    }
}