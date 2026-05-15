namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public static class Game
    {
        public static IGameServices Services { get; private set; }

        public static void Initialize(IGameServices services) => Services = services; 
    }
}
