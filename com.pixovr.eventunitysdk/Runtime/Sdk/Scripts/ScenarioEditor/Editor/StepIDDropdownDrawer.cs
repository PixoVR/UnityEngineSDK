#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PixoVR.Event.Editor
{
    [CustomPropertyDrawer(typeof(StepIDDropdownAttribute))]
    public class StepIDDropdownDrawer : PropertyDrawer
    {
        private string[] namesCache;

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            namesCache = ItemIDsSettings.GetOrCreateSettings().itemIds.Select(i => i.name).ToArray();

            return base.CreatePropertyGUI(property);
        }

        public override void OnGUI(Rect rect, SerializedProperty property, GUIContent label)
        {
            var stepItemSo = property.serializedObject.targetObject as StepItemSO;

            namesCache = stepItemSo.dataOwner.listOfSteps.ConvertAll(s => s.stepID).ToArray();

            int currentIndex = 0;
            var currentValue = property.stringValue;

            for (int i = 0; i < stepItemSo.dataOwner.listOfSteps.Count; i++)
            {
                if (currentValue == stepItemSo.dataOwner.listOfSteps[i].stepID)
                {
                    currentIndex = i;

                    break;
                }
            }

            property.stringValue = namesCache[EditorGUI.Popup(rect, label.text, currentIndex, namesCache)];
        }
    }
}
#endif