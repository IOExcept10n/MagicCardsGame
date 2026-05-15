using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    public static class GameExtensions
    {
        public static GameServicesProvider GetAllServices(this IGameServices gameServices) => gameServices as GameServicesProvider;

        public static SettingsService GetSettings(this IGameServices gameServices) => (gameServices as GameServicesProvider).Settings;
    }
}
