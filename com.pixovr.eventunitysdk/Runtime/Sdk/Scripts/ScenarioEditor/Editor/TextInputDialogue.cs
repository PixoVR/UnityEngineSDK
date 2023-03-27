using System;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
#endif
using UnityEngine;

namespace PixoVR.Event.Editor
{
#if UNITY_EDITOR
    public class TextInputDialogue : OdinEditorWindow
    {
        [HideInInspector] public Action<string> onClose;

        public static void ShowDialogue(string message, Action<string> onClose)
        {
            var window = GetWindow<TextInputDialogue>(true, message, true);
            window.onClose = onClose;
        }

        public string text;

        [Button(ButtonSizes.Small)]
        public void OK()
        {
            onClose?.Invoke(text);
            Close();
        }
    }
#endif
}