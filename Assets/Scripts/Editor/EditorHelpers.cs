using System.IO;
using UnityEditor;
using UnityEngine;

namespace SlotGame.EditorTools
{
    /// <summary>Small functions shared by the editor tools.</summary>
    internal static class EditorHelpers
    {
        public static T Load<T>(string path) where T : Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);

            if (asset == null)
            {
                throw new FileNotFoundException("Slot Game setup: this file is missing: " + path);
            }

            return asset;
        }

        public static Sprite LoadSprite(string name) => Load<Sprite>(ProjectPaths.UI + name + ".png");

        /// <summary>Loads the asset, or creates it the first time. This keeps links to it safe when setup runs again.</summary>
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        // The fields in the game scripts are private, so the editor sets them the same way the Inspector does.

        public static void SetReference(Object target, string field, Object value)
        {
            if (value == null)
            {
                throw new System.ArgumentException("Slot Game setup: nothing to put in the field: " + field);
            }

            var serialized = new SerializedObject(target);
            FindField(serialized, field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetReferences(Object target, string field, Object[] values)
        {
            foreach (Object value in values)
            {
                if (value == null)
                {
                    throw new System.ArgumentException("Slot Game setup: nothing to put in the field: " + field);
                }
            }

            var serialized = new SerializedObject(target);
            SerializedProperty array = FindField(serialized, field);
            array.arraySize = values.Length;

            for (int i = 0; i < values.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static SerializedProperty FindField(SerializedObject serialized, string field)
        {
            SerializedProperty property = serialized.FindProperty(field);

            if (property == null)
            {
                throw new System.ArgumentException("Slot Game setup: field not found: " + field);
            }

            return property;
        }
    }
}
