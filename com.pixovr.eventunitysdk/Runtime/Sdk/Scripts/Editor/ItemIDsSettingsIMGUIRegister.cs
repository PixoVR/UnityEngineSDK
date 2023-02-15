#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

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