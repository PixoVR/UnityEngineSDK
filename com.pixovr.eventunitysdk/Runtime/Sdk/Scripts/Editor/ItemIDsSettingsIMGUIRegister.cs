#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using PixoVR.Event;
using PixoVR.Event.Editor;
using UnityEditor;

public class StepItemPostprocessor : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(
        string[] importedAssets,
        string[] deletedAssets,
        string[] movedAssets,
        string[] movedFromAssetPaths
    )
    {
        bool validateScenario = false;

        for (int i = 0; i < deletedAssets.Length; i++)
        {
            var asset = deletedAssets[i];

            if (asset.Contains(ScenarioEditorWindow.ScenarioRootPath))
            {
                CheckScenarioData(asset);
                validateScenario = true;
            }
        }

        for (int i = 0; i < movedAssets.Length; i++)
        {
            var asset = movedAssets[i];

            if (asset.Contains(ScenarioEditorWindow.ScenarioRootPath))
            {
                CheckScenarioData(asset);
                validateScenario = true;
            }
        }

        for (int i = 0; i < movedFromAssetPaths.Length; i++)
        {
            var asset = movedFromAssetPaths[i];

            if (asset.Contains(ScenarioEditorWindow.ScenarioRootPath))
            {
                CheckScenarioData(asset);
                validateScenario = true;
            }
        }

        for (int i = 0; i < importedAssets.Length; i++)
        {
            var asset = importedAssets[i];

            if (asset.Contains(ScenarioEditorWindow.ScenarioRootPath))
            {
                CheckScenarioData(asset);
                validateScenario = true;
            }
        }

        if (validateScenario)
        {
            string[] guids = AssetDatabase.FindAssets(
                                                      "t:ScenariosDataSO",
                                                      new[]
                                                      {
                                                          Path.GetDirectoryName(ScenarioEditorWindow.ScenarioRootPath)
                                                      }
                                                     );

            foreach (string guid in guids)
            {
                AssetDatabase.LoadAssetAtPath<ScenariosDataSO>(AssetDatabase.GUIDToAssetPath(guid))?.Validate();
            }
        }
    }

    private static void CheckScenarioData(string asset)
    {
        var directory = Path.GetDirectoryName(asset);

        if (directory.Contains(ScenarioEditorWindow.StepsDirectoryName))
        {
            string[] guids = AssetDatabase.FindAssets("t:StepsDataSO", new[] {Path.GetDirectoryName(directory)});

            foreach (string guid in guids)
            {
                var stepsData = AssetDatabase.LoadAssetAtPath<StepsDataSO>(AssetDatabase.GUIDToAssetPath(guid));
                stepsData?.Rebuild();
            }
        }
    }
}

static class ItemIDsSettingsIMGUIRegister
{
    [SettingsProvider]
    public static SettingsProvider CreateMyCustomSettingsProvider()
    {
        // First parameter is the path in the Settings window.
        // Second parameter is the scope of this setting: it only appears in the Project Settings window.
        var provider = new SettingsProvider("Project/ItemIDsSettings", SettingsScope.Project)
        {
            // By default the last token of the path is used as display name if no label is provided.
            label = "Items",

            // Create the SettingsProvider and initialize its drawing (IMGUI) function in place:
            guiHandler = (searchContext) =>
                         {
                             var settings = ItemIDsSettings.GetSerializedSettings();
                             EditorGUILayout.PropertyField(settings.FindProperty("itemIds"));

                             settings.ApplyModifiedProperties();
                             EditorUtility.SetDirty(settings.targetObject);
                         },

            // Populate the search keywords to enable smart search filtering and label highlighting:
            keywords = new HashSet<string>(new[] {"Items", "Names"})
        };

        return provider;
    }
}
#endif