using Madbox.Entities;
using UnityEditor;
using UnityEngine;

namespace Madbox.Entities.Editor
{
    /// <summary>
    /// Compact list row: attribute asset and base value side by side without per-field labels.
    /// </summary>
    [CustomPropertyDrawer(typeof(EntityAttributeEntry))]
    public sealed class EntityAttributeEntryPropertyDrawer : PropertyDrawer
    {
        private const float Gap = 4f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUIUtility.singleLineHeight;
            SerializedProperty onValueChanged = property.FindPropertyRelative("onValueChanged");
            if (onValueChanged != null)
            {
                height += EditorGUIUtility.standardVerticalSpacing;
                height += EditorGUI.GetPropertyHeight(onValueChanged, GUIContent.none, true);
            }

            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty attributeProp = property.FindPropertyRelative("attribute");
            SerializedProperty baseValueProp = property.FindPropertyRelative("baseValue");
            SerializedProperty onValueChanged = property.FindPropertyRelative("onValueChanged");

            float line = EditorGUIUtility.singleLineHeight;
            float half = (position.width - Gap) * 0.5f;

            var topRow = new Rect(position.x, position.y, position.width, line);
            var left = new Rect(topRow.x, topRow.y, half, line);
            var right = new Rect(topRow.x + half + Gap, topRow.y, half, line);

            EditorGUI.PropertyField(left, attributeProp, GUIContent.none);
            EditorGUI.PropertyField(right, baseValueProp, GUIContent.none);

            if (onValueChanged != null)
            {
                float eventHeight = EditorGUI.GetPropertyHeight(onValueChanged, GUIContent.none, true);
                var eventRect = new Rect(
                    position.x,
                    position.y + line + EditorGUIUtility.standardVerticalSpacing,
                    position.width,
                    eventHeight);
                EditorGUI.PropertyField(eventRect, onValueChanged, GUIContent.none, true);
            }
        }
    }
}
