using System;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.Editor.World
{
    [CustomEditor(typeof(InteractiveObject), true)]
    public class InteractiveObjectEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var saveable = (InteractiveObject)target;

            EditorGUILayout.Space(10);

            EditorGUILayout.LabelField("Save System", EditorStyles.boldLabel);

            if (string.IsNullOrEmpty(GetId(saveable)))
            {
                if (GUILayout.Button("Generate ID"))
                {
                    GenerateId(saveable);
                }
            }
            else
            {
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.TextField("ID", GetId(saveable));

                if (GUILayout.Button("Regenerate"))
                {
                    GenerateId(saveable);
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        private string GetId(InteractiveObject obj)
        {
            var field = typeof(InteractiveObject)
                .GetField("id", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            return (string)field?.GetValue(obj);
        }

        private void GenerateId(InteractiveObject obj)
        {
            var field = typeof(InteractiveObject)
                .GetField("id", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            Undo.RecordObject(obj, "Generate Save ID");

            field.SetValue(obj, Guid.NewGuid().ToString());

            EditorUtility.SetDirty(obj);
        }
    }
}
