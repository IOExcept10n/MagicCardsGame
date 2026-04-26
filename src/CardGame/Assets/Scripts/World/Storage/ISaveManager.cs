using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public interface ISaveManager
    {
        bool SaveExists(string slot);

        void LoadGame(string slot);

        void StartNewGame(NewGameAsset newGameConfig, string slot);

        void ReloadFromCurrentSave();

        void TransitionToScene(SceneReference scene, string targetCheckpointId = null);

        void SaveGame(string checkpointId = null);
    }
}
