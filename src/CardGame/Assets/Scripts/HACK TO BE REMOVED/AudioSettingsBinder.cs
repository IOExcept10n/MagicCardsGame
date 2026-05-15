using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets.Scripts.HACK_TO_BE_REMOVED
{
    public sealed class AudioSettingsBinder : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;

        private const string MASTER = "MasterVolume";
        private const string MUSIC = "MusicVolume";
        private const string SFX = "SfxVolume";

        public void Apply(AudioSettingsSection settings)
        {
            SetVolume(MASTER, settings.MasterVolume.Value);
            SetVolume(MUSIC, settings.MusicVolume.Value);
            SetVolume(SFX, settings.SfxVolume.Value);

            settings.Mute.OnChanged += OnMuteChanged;

            settings.MasterVolume.OnChanged += OnMasterChanged;
            settings.SfxVolume.OnChanged += OnSfxChanged;
            settings.MusicVolume.OnChanged += OnMusicChanged;
        }

        private void OnMuteChanged(bool newValue) => AudioListener.volume = newValue ? 0 : 1;

        private void OnMusicChanged(float newValue) => SetVolume(MUSIC, newValue);

        private void OnSfxChanged(float newValue) => SetVolume(SFX, newValue);

        private void OnMasterChanged(float newValue) => SetVolume(MASTER, newValue);

        private void SetVolume(string parameter, float volume)
        {
            volume = Mathf.Clamp(volume, 0.0001f, 1f);

            float db = Mathf.Log10(volume) * 20f;

            mixer.SetFloat(parameter, db);
        }
    }
}
