#if UNITY_EDITOR
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace PixoVR.Event
{
    public static class FunctionValueDrawer
    {
        public static string Draw(Function function, string value, GUIContent label, StepItemSO stepItemSo)
        {
            switch (function)
            {
                case Function.PLAY_VOICE_OVER:
                {
                    if (stepItemSo.owner.owner.VoiceOverData == null)
                    {
                        goto default;
                    }

                    var names = stepItemSo.owner.owner.VoiceOverData.voiceOverInfos.ConvertAll(v => v.id);

                    return SirenixEditorFields.Dropdown(label, value, names);
                }
                default:
                {
                    return EditorGUILayout.TextField(label, value);
                }
            }
        }
    }
}
#endif