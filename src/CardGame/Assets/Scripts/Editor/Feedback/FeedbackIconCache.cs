using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Feedback.Editor
{
    public static class FeedbackIconCache
    {
        private static readonly Dictionary<Type, Texture2D> cache = new();

        public static Texture2D GetIcon(Type type)
        {
            if (cache.TryGetValue(type, out var icon))
                return icon;

            string path = GetPath(type);
            icon = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (icon == null)
            {
                Debug.LogWarning($"Could not load icon for type {type.Name} at path {path}. Using default icon.");
                icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Editor/FeedbackIcons/default.png");
            }
            cache[type] = icon;
            return icon;
        }

        private static string GetPath(Type type)
        {
            string name = type.Name;

            if (name.Contains("Animation"))
                return "Assets/Editor/FeedbackIcons/anim.png";

            if (name.Contains("Sound"))
                return "Assets/Editor/FeedbackIcons/sound.png";

            if (name.Contains("Visual"))
                return "Assets/Editor/FeedbackIcons/vfx.png";

            if (name.Contains("Camera"))
                return "Assets/Editor/FeedbackIcons/camera.png";

            if (name.Contains("Postprocessing"))
                return "Assets/Editor/FeedbackIcons/postfx.png";

            return "Assets/Editor/FeedbackIcons/default.png";
        }
    }
}
