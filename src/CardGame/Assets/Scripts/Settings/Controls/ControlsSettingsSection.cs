using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls
{
    public class ControlsSettingsSection : SettingsSection
    {
        private readonly InputActionAsset asset;
        private readonly IBindingOverrideStorage overrideStorage;

        public ControlSchemeSubsection KeyboardMouse { get; }
        public ControlSchemeSubsection Gamepad { get; }
        public IReadOnlyList<ControlSchemeSubsection> Subsections { get; }

        public ControlsSettingsSection(
            ISettingsStorage storage,
            InputActionAsset asset,
            IBindingOverrideStorage overrideStorage)
            : base(storage, "Управление")
        {
            this.asset = asset;
            this.overrideStorage = overrideStorage;

            string overridesJson = overrideStorage?.LoadOverridesJson();
            if (!string.IsNullOrEmpty(overridesJson))
                asset.LoadBindingOverridesFromJson(overridesJson);

            KeyboardMouse = new ControlSchemeSubsection(asset, "Keyboard&Mouse", excludeMouseBindings: true);
            Gamepad = new ControlSchemeSubsection(asset, "Gamepad", excludeMouseBindings: false);
            Subsections = new[] { KeyboardMouse, Gamepad };
        }

        public void Persist()
        {
            overrideStorage?.SaveOverridesJson(asset.SaveBindingOverridesAsJson());
        }

        public void ResetSubsection(ControlSchemeSubsection subsection)
        {
            if (subsection == null) return;
            foreach (var entry in subsection.Entries)
                entry.Action.RemoveBindingOverride(entry.BindingIndex);
            Persist();
        }

        public void ResetAllControls()
        {
            asset.RemoveAllBindingOverrides();
            Persist();
        }

        public override void ResetToDefaults()
        {
            ResetAllControls();
        }
    }
}
