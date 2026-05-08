using System;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Navigation
{
    public static class ControlSchemeService
    {
        public const string KeyboardMouseSchemeName = "Keyboard&Mouse";
        public const string GamepadSchemeName = "Gamepad";

        public static string Current { get; private set; } = KeyboardMouseSchemeName;
        public static bool IsGamepad => !string.IsNullOrEmpty(Current) && Current.Contains("Gamepad");

        public static event Action<string> OnSchemeChanged;

        public static void Notify(PlayerInput input)
        {
            if (input == null) return;
            var scheme = string.IsNullOrEmpty(input.currentControlScheme) ? KeyboardMouseSchemeName : input.currentControlScheme;
            if (scheme == Current) return;
            Current = scheme;
            OnSchemeChanged?.Invoke(scheme);
        }

        public static void NotifyExplicit(string scheme)
        {
            if (string.IsNullOrEmpty(scheme)) scheme = KeyboardMouseSchemeName;
            if (scheme == Current) return;
            Current = scheme;
            OnSchemeChanged?.Invoke(scheme);
        }
    }
}
