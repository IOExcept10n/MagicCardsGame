using System.Collections.Generic;
using System.Text.RegularExpressions;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class SettingsSection
    {
        // Finds all occurencies before capital letters
        private static readonly Regex PascalCaseRegex = new("(?<!^)(?=[A-Z])", RegexOptions.Compiled);

        public string Category { get; }

        private readonly ISettingsStorage storage;
        private readonly List<ISetting> settings = new();

        public SettingsSection(ISettingsStorage storage, string category)
        {
            this.storage = storage;
            Category = category;
        }

        public IReadOnlyList<ISetting> Settings => settings;

        public virtual void ResetToDefaults() { }

        protected void Register(ISetting setting) => settings.Add(setting);

        protected ISetting<float> MakeRangeSetting(string key, float defaultValue = 0f, string displayName = null, float minValue = 0f, float maxValue = 1f)
        {
            var setting = new RangeSetting($"{GetType().Name}.{key}", displayName ?? GetVisualName(key), defaultValue, minValue, maxValue, storage);
            Register(setting);
            return setting;
        }

        protected ISetting<T> MakeSetting<T>(string key, T defaultValue = default, string displayName = null)
        {
            var setting = new Setting<T>($"{GetType().Name}.{key}", displayName ?? GetVisualName(key), defaultValue, storage);
            Register(setting);
            return setting;
        }

        public static string GetVisualName(string propertyName) => PascalCaseRegex.Replace(propertyName, " ");
    }
}
