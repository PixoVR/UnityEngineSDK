using PixoVR.Event.Editor;
#if UNITY_EDITOR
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
#if LightsInspection
                    $"{ScenarioEditorWindow.ScenariosRootPath}/LightsInspection.asset"
#endif

#if BrakesInspection
            $"{ScenarioEditorWindow.ScenariosRootPath}/BrakesInspection.asset"
#endif
            
#if InVehicleInspection
            $"{ScenarioEditorWindow.ScenariosRootPath}/InVehicle.asset"
#endif
                                                              );
            scenariosData.Validate();
        }
    }
}
#endif
