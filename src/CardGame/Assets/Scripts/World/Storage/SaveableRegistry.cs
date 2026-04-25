using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public class SaveableRegistry
    {
        private static List<ISaveable> saveables = new();

        public static void Register(ISaveable obj) => saveables.Add(obj);
        public static void Unregister(ISaveable obj) => saveables.Remove(obj);

        public static List<ISaveable> GetAll() => saveables;
    }
}
