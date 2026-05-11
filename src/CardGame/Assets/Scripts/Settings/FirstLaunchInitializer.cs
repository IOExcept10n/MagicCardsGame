using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public static class FirstLaunchInitializer
    {
        public const string SentinelKey = "settings.initialized";

        public static bool IsFirstLaunch(ISettingsStorage storage) => !storage.HasKey(SentinelKey);

        public static void MarkInitialized(ISettingsStorage storage) =>
            storage.Save(SentinelKey, true);

        public static void PopulateDefaultsIfNeeded(ISettingsStorage storage)
        {
            if (!IsFirstLaunch(storage)) return;

            storage.Save("GraphicsSettingsSection.Fullscreen", Screen.fullScreen);

            MarkInitialized(storage);
        }
    }
}
