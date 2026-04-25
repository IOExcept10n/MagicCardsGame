using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public interface ISaveable
    {
        string ObjectId { get; }
        ObjectState CaptureState();
        void RestoreState(ObjectState state);
    }
}
