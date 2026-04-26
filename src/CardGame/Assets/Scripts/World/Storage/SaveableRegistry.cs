using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public class SaveableRegistry
    {
        private static Dictionary<string, ISaveable> saveables = new();

        public static void Register(ISaveable obj) => saveables.Add(obj.ObjectId, obj);
        public static void Unregister(ISaveable obj) => saveables.Remove(obj.ObjectId);

        public static ISaveable GetById(string id) => saveables[id];
        
        public static bool TryGetById(string id, out ISaveable obj) => saveables.TryGetValue(id, out obj);

        public static IReadOnlyCollection<ISaveable> GetAll() => saveables.Values;
    }
}
