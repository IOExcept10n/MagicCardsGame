using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.Editor.Database
{
    public abstract class DatabaseAssetEditor<TAsset, TDefinition> : UnityEditor.Editor
        where TAsset : ScriptableObject
        where TDefinition : ScriptableObject
    {
        protected abstract SerializedProperty GetListProperty();

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            GUILayout.Space(10);

            if (GUILayout.Button("Auto Fill Database"))
            {
                FillDatabase();
            }
        }

        private void FillDatabase()
        {
            var listProperty = GetListProperty();
            listProperty.ClearArray();

            string filter = $"t:{typeof(TDefinition).Name}";
            string[] guids = AssetDatabase.FindAssets(filter);

            var assets = guids
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<TDefinition>(path))
                .Where(asset => asset != null)
                .ToList();

            listProperty.arraySize = assets.Count;

            for (int i = 0; i < assets.Count; i++)
            {
                listProperty.GetArrayElementAtIndex(i).objectReferenceValue = assets[i];
            }

            serializedObject.ApplyModifiedProperties();

            Debug.Log($"Filled {typeof(TDefinition).Name}: {assets.Count} items");
        }
    }
}
