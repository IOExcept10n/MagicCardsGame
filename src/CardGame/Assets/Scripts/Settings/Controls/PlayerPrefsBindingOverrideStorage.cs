using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls
{
    public class PlayerPrefsBindingOverrideStorage : IBindingOverrideStorage
    {
        private const string Key = "Controls.BindingOverrides";

        public string LoadOverridesJson() =>
            PlayerPrefs.HasKey(Key) ? PlayerPrefs.GetString(Key) : null;

        public void SaveOverridesJson(string json)
        {
            PlayerPrefs.SetString(Key, json ?? string.Empty);
            PlayerPrefs.Save();
        }
    }
}
