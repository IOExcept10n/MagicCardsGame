using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public static class SettingsApplier
    {
        public static void Apply(SettingsService svc)
        {
            if (svc == null) return;

            ApplyGraphics(svc.Graphics);
            ApplyAudio(svc.Audio);
            // Controls: bindings are loaded into the InputActionAsset by ControlsSettingsSection's constructor.
            // Music/SFX volumes require an AudioMixer asset to drive — not present yet.
        }

        private static void ApplyGraphics(GraphicsSettingsSection graphics)
        {
            if (graphics == null) return;

            bool fullscreen = graphics.Fullscreen.Value;

            if (graphics.ResolutionIndex is ResolutionSetting resolutionSetting
                && resolutionSetting.TryGetCurrentResolution(out var res))
            {
                Screen.SetResolution(res.width, res.height, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed, res.refreshRateRatio);
            }
            else
            {
                Screen.fullScreen = fullscreen;
            }
        }

        private static void ApplyAudio(AudioSettingsSection audio)
        {
            if (audio == null) return;

            AudioListener.volume = audio.Mute.Value ? 0f : Mathf.Clamp01(audio.MasterVolume.Value);
        }
    }
}
