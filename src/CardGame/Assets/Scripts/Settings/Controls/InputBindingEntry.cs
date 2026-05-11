using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls
{
    public class InputBindingEntry
    {
        public InputActionMap Map { get; }
        public InputAction Action { get; }
        public int BindingIndex { get; }

        public string DisplayLabel => $"{Map.name} / {Action.name}";

        public string CurrentBinding =>
            Action.GetBindingDisplayString(BindingIndex, InputBinding.DisplayStringOptions.DontUseShortDisplayNames);

        public InputBindingEntry(InputActionMap map, InputAction action, int bindingIndex)
        {
            Map = map;
            Action = action;
            BindingIndex = bindingIndex;
        }
    }
}
