using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Controls;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views
{
    public class SettingsControlsSectionView : MonoBehaviour
    {
        [SerializeField] private Transform keyboardMouseContainer;
        [SerializeField] private Transform gamepadContainer;
        [SerializeField] private InputBindingRowView rowPrefab;

        [SerializeField] private Button resetKeyboardMouseButton;
        [SerializeField] private Button resetGamepadButton;
        [SerializeField] private Button resetAllButton;

        [SerializeField] private InteractiveRebindController rebindController;

        private readonly List<InputBindingRowView> rows = new();
        private ControlsSettingsSection section;

        public void Build(ControlsSettingsSection controlsSection)
        {
            section = controlsSection;
            ClearRows();

            if (section == null) return;

            BuildSubsection(keyboardMouseContainer, section.KeyboardMouse);
            BuildSubsection(gamepadContainer, section.Gamepad);

            WireResetButton(resetKeyboardMouseButton, () => { section.ResetSubsection(section.KeyboardMouse); RefreshAllRows(); });
            WireResetButton(resetGamepadButton, () => { section.ResetSubsection(section.Gamepad); RefreshAllRows(); });
            WireResetButton(resetAllButton, () => { section.ResetAllControls(); RefreshAllRows(); });
        }

        private void BuildSubsection(Transform container, ControlSchemeSubsection subsection)
        {
            if (container == null || rowPrefab == null) return;

            foreach (var entry in subsection.Entries)
            {
                var row = Instantiate(rowPrefab, container);
                row.Bind(entry, () =>
                {
                    if (rebindController == null) return;
                    rebindController.StartRebind(entry, subsection.SchemeName, () =>
                    {
                        section.Persist();
                        row.RefreshLabel();
                    });
                });
                rows.Add(row);
            }
        }

        private void WireResetButton(Button button, System.Action handler)
        {
            if (button == null) return;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => handler?.Invoke());
        }

        private void RefreshAllRows()
        {
            foreach (var row in rows)
                if (row != null) row.RefreshLabel();
        }

        private void ClearRows()
        {
            foreach (var row in rows)
                if (row != null) Destroy(row.gameObject);
            rows.Clear();
        }
    }
}
