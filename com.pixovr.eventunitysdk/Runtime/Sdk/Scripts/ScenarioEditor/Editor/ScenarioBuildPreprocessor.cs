using PixoVR.Event.Editor;
using UnityEditor;
using UnityEditor.Build;

namespace PixoVR.Event.ScenarioEditor.Build
{
    public class ScenarioBuildPreprocessor : IPreprocessBuild
    {
        public int callbackOrder { get; }

        public void OnPreprocessBuild(BuildTarget target, string path)
        {
            var scenariosData =
                AssetDatabase.LoadAssetAtPath<ScenariosDataSO>(
                                                               $"{ScenarioEditorWindow.ScenarioRootPath}/ScenariosData.asset"
                                                              );

            scenariosData.Validate();
        }
    }
}