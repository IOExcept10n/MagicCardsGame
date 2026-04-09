namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class AudioSettingsSection : SettingsSection
    {
        public AudioSettingsSection(ISettingsStorage storage)
            : base(storage, "Audio")
        {
            MasterVolume = MakeRangeSetting(nameof(MasterVolume), 1f);
            MusicVolume = MakeRangeSetting(nameof(MusicVolume), 1f);
            SfxVolume = MakeRangeSetting(nameof(SfxVolume), 1f);
            Mute = MakeSetting(nameof(Mute), false);
        }

        public ISetting<float> MasterVolume { get; }
        public ISetting<float> MusicVolume { get; }
        public ISetting<float> SfxVolume { get; }

        public ISetting<bool> Mute { get; }
    }
}