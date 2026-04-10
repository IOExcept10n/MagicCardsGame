using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public interface IDefinitionDatabase<T> where T : IDefinition
    {
        T Get(string id);

        bool TryGet(string id, out T definition);

        IReadOnlyList<T> All { get; }
    }
}
