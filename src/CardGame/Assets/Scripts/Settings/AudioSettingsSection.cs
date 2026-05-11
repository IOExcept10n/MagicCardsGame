namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class AudioSettingsSection : SettingsSection
    {
        public AudioSettingsSection(ISettingsStorage storage)
            : base(storage, "Аудио")
        {
            MasterVolume = MakeRangeSetting(nameof(MasterVolume), DefaultSettings.MasterVolume, "Общая громкость");
            MusicVolume = MakeRangeSetting(nameof(MusicVolume), DefaultSettings.MusicVolume, "Громкость музыки");
            SfxVolume = MakeRangeSetting(nameof(SfxVolume), DefaultSettings.SfxVolume, "Громкость эффектов");
            Mute = MakeSetting(nameof(Mute), DefaultSettings.Mute, "Выключить звук");
        }

        public ISetting<float> MasterVolume { get; }
        public ISetting<float> MusicVolume { get; }
        public ISetting<float> SfxVolume { get; }

        public ISetting<bool> Mute { get; }

        public override void ResetToDefaults()
        {
            MasterVolume.SetValue(DefaultSettings.MasterVolume);
            MusicVolume.SetValue(DefaultSettings.MusicVolume);
            SfxVolume.SetValue(DefaultSettings.SfxVolume);
            Mute.SetValue(DefaultSettings.Mute);
        }
    }
}