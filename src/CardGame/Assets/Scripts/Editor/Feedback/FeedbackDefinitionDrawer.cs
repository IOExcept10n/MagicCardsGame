using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Feedback.Editor
{
    [CustomPropertyDrawer(typeof(FeedbackDefinition))]
    public class FeedbackDefinitionDrawer : PropertyDrawer
    {
        private ReorderableList list;
        private bool foldout = true;

        private const float HeaderHeight = 22;
        private const float ButtonsHeight = 32;
        private const float Padding = 4;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!foldout)
                return HeaderHeight;

            EnsureList(property);

            float height = HeaderHeight;
            height += Padding;
            height += ButtonsHeight;
            height += Padding;
            height += list.GetHeight();

            return height;
        }

        public override void OnGUI(Rect rect, SerializedProperty property, GUIContent label)
        {
            EnsureList(property);

            var actionsProp = property.FindPropertyRelative("actions");

            var headerRect = new Rect(rect.x, rect.y, rect.width, HeaderHeight);

            DrawHeader(headerRect, property, label, actionsProp.arraySize);

            if (!foldout)
                return;

            rect.y += HeaderHeight + Padding;

            var buttonsRect = new Rect(rect.x, rect.y, rect.width, ButtonsHeight);
            DrawAddButtons(buttonsRect, property);

            rect.y += ButtonsHeight + Padding;

            var listRect = new Rect(rect.x, rect.y, rect.width, list.GetHeight());
            list.DoList(listRect);
        }

        private void DrawHeader(Rect rect, SerializedProperty property, GUIContent label, int count)
        {
            var bg = rect;
            bg.xMin -= 2;
            bg.xMax += 2;
            GUI.Box(bg, GUIContent.none, EditorStyles.helpBox);

            // Foldout
            var foldRect = new Rect(rect.x + 15, rect.y + 2, 16, 16);
            foldout = EditorGUI.Foldout(foldRect, foldout, GUIContent.none);

            // Label + count
            var labelRect = new Rect(rect.x + 20, rect.y + 2, rect.width - 20, 16);
            EditorGUI.LabelField(labelRect, $"{label.text}  ({count})", EditorStyles.boldLabel);
        }

        private void EnsureList(SerializedProperty property)
        {
            var actionsProp = property.FindPropertyRelative("actions");

            bool hasNull = false;
            for (int i = 0; i < actionsProp.arraySize; i++)
            {
                var actionType = actionsProp.GetArrayElementAtIndex(i).managedReferenceValue?.GetType();
                if (actionType == null || actionType.IsAbstract)
                {
                    hasNull = true;
                    break;
                }
            }

            if (hasNull)
            {
                EditorGUILayout.HelpBox(
                    "List contains null Actions. They will be removed automatically.",
                    MessageType.Warning);
            }

            for (int i = actionsProp.arraySize - 1; i >= 0; i--)
            {
                SerializedProperty element = actionsProp.GetArrayElementAtIndex(i);
                var elementType = element.managedReferenceValue?.GetType();
                if (elementType == null || elementType.IsAbstract)
                {
                    actionsProp.DeleteArrayElementAtIndex(i);
                    Debug.LogWarning("Null Action reference removed from FeedbackDefinition.");
                }
            }

            if (list != null) return;

            list = new ReorderableList(property.serializedObject, actionsProp, true, false, true, true);

            list.drawElementCallback = (rect, index, active, focused) =>
            {
                var element = actionsProp.GetArrayElementAtIndex(index);
                rect.y += 2;
                rect.height = EditorGUI.GetPropertyHeight(element, true);
                EditorGUI.PropertyField(rect, element, GUIContent.none, true);
            };

            list.elementHeightCallback = (index) =>
            {
                var element = actionsProp.GetArrayElementAtIndex(index);
                return EditorGUI.GetPropertyHeight(element, true) + 4;
            };
        }

        private void DrawAddButtons(Rect rect, SerializedProperty property)
        {
            var actionsProp = property.FindPropertyRelative("actions");
            var types = FeedbackActionTypeCache.Types;

            int count = types.Length;
            float buttonWidth = rect.width / count;

            for (int i = 0; i < count; i++)
            {
                var type = types[i];
                var buttonRect = new Rect(rect.x + i * buttonWidth, rect.y, buttonWidth - 2, rect.height);

                var icon = FeedbackIconCache.GetIcon(type);

                EditorGUIUtility.SetIconSize(new Vector2(16, 16));

                var content = new GUIContent(" " + FeedbackActionTypeCache.GetVisualName(type.Name), icon);

                if (GUI.Button(buttonRect, content))
                {
                    int index = actionsProp.arraySize;
                    actionsProp.InsertArrayElementAtIndex(index);

                    var element = actionsProp.GetArrayElementAtIndex(index);
                    element.managedReferenceValue = Activator.CreateInstance(type);

                    property.serializedObject.ApplyModifiedProperties();
                }

                EditorGUIUtility.SetIconSize(Vector2.zero);
            }
        }
    }
}
