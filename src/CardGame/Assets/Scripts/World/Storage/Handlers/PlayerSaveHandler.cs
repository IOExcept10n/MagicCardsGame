using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Handlers
{
    public static class PlayerSaveHandler
    {
        public static PlayerData Capture(Character player) => new();

        public static void Restore(Character player, PlayerData data) { }
    }
}
