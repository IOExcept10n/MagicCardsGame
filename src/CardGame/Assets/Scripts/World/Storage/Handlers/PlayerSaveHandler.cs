using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Handlers
{
    public static class PlayerSaveHandler
    {
        public static PlayerData Capture(Character player)
        {
            return new PlayerData
            {
                position = player.transform.position,
                hasPosition = true,
            };
        }

        public static void Restore(Character player, PlayerData data)
        {
            if (data.hasPosition)
                player.transform.position = data.position;
        }
    }
}
