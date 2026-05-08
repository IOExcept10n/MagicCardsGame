using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class PlayerPrefsStorage : ISettingsStorage
    {
        public bool HasKey(string key) => PlayerPrefs.HasKey(key);


        public T Load<T>(string key, T defaultValue)
        {
            if (!PlayerPrefs.HasKey(key))
                return defaultValue;

            object value;

            if (typeof(T) == typeof(int))
                value = PlayerPrefs.GetInt(key);
            else if (typeof(T) == typeof(float))
                value = PlayerPrefs.GetFloat(key);
            else if (typeof(T) == typeof(string))
                value = PlayerPrefs.GetString(key);
            else if (typeof(T) == typeof(bool))
                value = PlayerPrefs.GetInt(key) == 1;
            else try
                {
                    value = JsonUtility.FromJson(PlayerPrefs.GetString(key), typeof(T));
                }
                catch
                {
                    value = defaultValue;
                    Save(key, defaultValue);
                }

            return (T)value;
        }

        public void Save<T>(string key, T value)
        {
            if (value is int i)
                PlayerPrefs.SetInt(key, i);
            else if (value is float f)
                PlayerPrefs.SetFloat(key, f);
            else if (value is string s)
                PlayerPrefs.SetString(key, s);
            else if (value is bool b)
                PlayerPrefs.SetInt(key, b ? 1 : 0);
            else try
                {
                    PlayerPrefs.SetString(key, JsonUtility.ToJson(value));
                }
                catch
                {
                }

            PlayerPrefs.Save();
        }
    }
}
