using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public interface ISaveStorage
    {
        void Save(string slot, SaveData data);

        SaveData Load(string slot);

        bool Exists(string slot);
    }
}
