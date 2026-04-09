using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class SettingsService
    {
        private readonly List<SettingsSection> sections;

        public IReadOnlyList<SettingsSection> Sections => sections;

        public AudioSettingsSection Audio { get; }
        public GraphicsSettingsSection Graphics { get; }

        public SettingsService() : this(new PlayerPrefsStorage())
        {
        }

        public SettingsService(ISettingsStorage storage)
        {
            Audio = new(storage);
            Graphics = new(storage);

            sections = new()
            {
                Audio,
                Graphics
            };
        }
    }
}
