using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class GraphicsSettingsSection : SettingsSection
    {
        public GraphicsSettingsSection(ISettingsStorage storage) : base(storage, "Graphics")
        {
            Fullscreen = MakeSetting(nameof(Fullscreen), DefaultSettings.Fullscreen);
            ResolutionIndex = new ResolutionSetting($"{nameof(GraphicsSettingsSection)}.{nameof(ResolutionIndex)}", "Resolution", storage);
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