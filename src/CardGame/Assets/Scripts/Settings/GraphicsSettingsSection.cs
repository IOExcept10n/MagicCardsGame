using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class GraphicsSettingsSection : SettingsSection
    {
        public GraphicsSettingsSection(ISettingsStorage storage) : base(storage, "Графика")
        {
            Fullscreen = MakeSetting(nameof(Fullscreen), DefaultSettings.Fullscreen, "Полноэкранный режим");
            ResolutionIndex = new ResolutionSetting($"{nameof(GraphicsSettingsSection)}.{nameof(ResolutionIndex)}", "Разрешение", storage);
            Register(ResolutionIndex);
        }

        public ISetting<bool> Fullscreen { get; } // Maybe window mode?
        public ISetting<int> ResolutionIndex { get; }

        public override void ResetToDefaults()
        {
            Fullscreen.SetValue(DefaultSettings.Fullscreen);
            ResolutionIndex.SetValue(DefaultSettings.ResolutionIndex);
        }
    }
}