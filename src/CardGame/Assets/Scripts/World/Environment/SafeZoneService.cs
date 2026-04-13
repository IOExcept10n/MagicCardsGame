using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment
{
    public static class SafeZoneService
    {
        public static bool IsInSafeZone { get; private set; }

        public static event Action<Character, bool> OnSafeZoneChanged;

        public static void EnterZone(Character character)
        {
            IsInSafeZone = true;
            OnSafeZoneChanged?.Invoke(character, true);
        }

        public static void ExitZone(Character character)
        {
            IsInSafeZone = false;
            OnSafeZoneChanged?.Invoke(character, false);
        }
    }
}
