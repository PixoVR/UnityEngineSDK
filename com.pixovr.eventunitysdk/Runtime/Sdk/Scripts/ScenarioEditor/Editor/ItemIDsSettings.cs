#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEditor;
using UnityEngine;

// Create a new type of Settings Asset.
class ItemIDsSettings : ScriptableObject
{
    [Serializable]
    public struct ItemID
    {
        public string name;
        public int id;
    }

    public const string settingsPath = "Assets/Resources/ItemIDsSettings.asset";
    public List<ItemID> itemIds;

    internal static ItemIDsSettings GetOrCreateSettings()
    {
        var settings = AssetDatabase.LoadAssetAtPath<ItemIDsSettings>(settingsPath);

        if (settings == null)
        {
            settings = CreateInstance<ItemIDsSettings>();
            settings.itemIds = new List<ItemID>();
            //TODO: remote itemID enum
            var names = Enum.GetNames(typeof(ItemID));

            for (int i = 0; i < names.Length; i++)
            {
                settings.itemIds.Add(new ItemID() {name = names[i], id = (int) Enum.Parse<int>(names[i])});
            }

            CheckOrCreateAssetsPath(settingsPath);
            AssetDatabase.CreateAsset(settings, settingsPath);
            AssetDatabase.SaveAssets();
        }

        return settings;
    }

    private static void CheckOrCreateAssetsPath(string path)
    {
        var splitedArray = path.Split('/');
        string currentPath = splitedArray[0];

        for (int i = 1; i < splitedArray.Length; i++)
        {
            if (!splitedArray[i].Contains("."))
            {
                if (!AssetDatabase.IsValidFolder(currentPath + "/" + splitedArray[i]))
                {
                    AssetDatabase.CreateFolder(currentPath, splitedArray[i]);
                }

                currentPath += "/" + splitedArray[i];
            }
        }
    }

    internal static SerializedObject GetSerializedSettings()
    {
        return new SerializedObject(GetOrCreateSettings());
    }
}
#endif