using System.Text.RegularExpressions;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEditor;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Feedback.Editor
{
    [CustomPropertyDrawer(typeof(FeedbackAction), true)]
    public class FeedbackActionDrawer : PropertyDrawer
    {
        private const float IconSize = 16;
        private const float HeaderHeight = 18;
        private const float Padding = 2;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, true) + HeaderHeight + Padding;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var type = fieldInfo.FieldType;
            var managedType = property.managedReferenceValue?.GetType();

            if (managedType == null)
            {
                Debug.LogWarning("Cannot visualize null feedback action.");
                return;
            }

            var headerRect = new Rect(position.x, position.y, position.width, HeaderHeight);

            string name = FeedbackActionTypeCache.GetVisualName(property.managedReferenceFullTypename);

            var icon = FeedbackIconCache.GetIcon(managedType);
            if (icon != null)
            {
                var iconRect = new Rect(headerRect.x, headerRect.y, IconSize, IconSize);
                GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
            }

            var labelRect = new Rect(headerRect.x + IconSize + 4, headerRect.y, headerRect.width, HeaderHeight);
            EditorGUI.LabelField(labelRect, name, EditorStyles.boldLabel);

            var bodyRect = position;
            bodyRect.y += HeaderHeight + Padding;
            bodyRect.height -= HeaderHeight + Padding;

            EditorGUI.PropertyField(bodyRect, property, true);
        }
    }
}
