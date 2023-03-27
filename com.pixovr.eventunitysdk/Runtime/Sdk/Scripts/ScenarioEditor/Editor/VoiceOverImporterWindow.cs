using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using PixoVR.Audio;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
#endif
using UnityEngine;
using yutokun;

namespace PixoVR.Event.Editor
{
#if UNITY_EDITOR
    public class VoiceOverImporterWindow : OdinEditorWindow
    {
        public const string VoiceOverDataPath = "Assets/VoiceOverData";

        [Sirenix.OdinInspector.FilePath(Extensions = "csv")]
        public string filePath;

        [MenuItem("Window/PIXO/Voiceover importer")]
        public static void Open()
        {
            GetWindow(typeof(VoiceOverImporterWindow), false, "Voiceover importer");
        }

        [Button]
        public void Import()
        {
            var sheet = CSVParser.LoadFromPath(filePath);
            var name = Path.GetFileNameWithoutExtension(filePath);

            var voiceOverDataPath = $"{VoiceOverDataPath}/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<VoiceOverData>(voiceOverDataPath);

            if (asset == null)
            {
                Directory.CreateDirectory(voiceOverDataPath);
                asset = VoiceOverData.CreateInstance<VoiceOverData>();
                AssetDatabase.CreateAsset(asset, voiceOverDataPath);
            }

            for (int i = 0; i < sheet.Count; i++)
            {
                string id = sheet[i][0];
                string text = sheet[i][1];

                if (!asset.voiceOverInfos.Any(v => v.id == id))
                {
                    asset.voiceOverInfos.Add(new VoiceOverInfo() {id = id});
                }

                var info = asset.voiceOverInfos.First(v => v.id == id);
                info.voiceOverText = text;

                string[] guids = AssetDatabase.FindAssets($"t:AudioClip {id}", new[] {$"{VoiceOverDataPath}/Clips"});

                AudioClip clip = null;

                foreach (string guid in guids)
                {
                    var fileName = Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guid));

                    if (fileName == id)
                    {
                        clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid));
                    }
                }

                if (clip != null)
                {
                    info.voiceOver = clip;
                }
                else
                {
                    Debug.LogWarning("No audio clip for " + id);
                }
            }

            EditorUtility.SetDirty(asset);
        }
    }
#endif
}