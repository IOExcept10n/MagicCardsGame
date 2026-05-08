using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class SettingsService
    {
        private readonly List<SettingsSection> sections;

        public IReadOnlyList<SettingsSection> Sections => sections;

        public AudioSettingsSection Audio { get; }
        public GraphicsSettingsSection Graphics { get; }
        public ControlsSettingsSection Controls { get; }

        public SettingsService() : this(new PlayerPrefsStorage(), null, null)
        {
        }

        public SettingsService(InputActionAsset inputAsset)
            : this(new PlayerPrefsStorage(), new PlayerPrefsBindingOverrideStorage(), inputAsset)
        {
        }

        public SettingsService(ISettingsStorage storage)
            : this(storage, null, null)
        {
        }

        public SettingsService(
            ISettingsStorage storage,
            IBindingOverrideStorage overrideStorage,
            InputActionAsset inputAsset)
        {
            FirstLaunchInitializer.PopulateDefaultsIfNeeded(storage);

            Audio = new AudioSettingsSection(storage);
            Graphics = new GraphicsSettingsSection(storage);

            sections = new List<SettingsSection> { Audio, Graphics };

            if (inputAsset != null)
            {
                Controls = new ControlsSettingsSection(storage, inputAsset, overrideStorage ?? new PlayerPrefsBindingOverrideStorage());
                sections.Add(Controls);
            }
        }

        public void ResetAll()
        {
            foreach (var section in sections)
                section.ResetToDefaults();
        }
    }
}
