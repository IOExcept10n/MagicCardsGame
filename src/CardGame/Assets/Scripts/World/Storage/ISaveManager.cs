namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public interface ISaveManager
    {
        bool SaveExists(string slot);

        void LoadGame(string slot);

        void StartNewGame(NewGameAsset newGameConfig, string slot);
        void SaveGame(string slot);
    }
}
