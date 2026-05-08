using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models
{
    [System.Serializable]
    public class SceneData
    {
        public SerializableDictionary<string, ObjectState> objects = new();
        public string playerSpawnerId;
    }
}
