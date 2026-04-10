using System;
using System.Collections.Generic;
using System.Linq;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public class DefinitionDatabase<T> : IDefinitionDatabase<T>
    where T : IDefinition
    {
        private readonly Dictionary<string, T> byId;
        private readonly List<T> all;

        public IReadOnlyList<T> All => all;

        public DefinitionDatabase(IEnumerable<T> definitions)
        {
            all = definitions.ToList();
            byId = new Dictionary<string, T>();

            foreach (var def in all)
            {
                if (string.IsNullOrEmpty(def.Id))
                    throw new Exception($"Definition of type {typeof(T)} has empty ID");

                if (byId.ContainsKey(def.Id))
                    throw new Exception($"Duplicate ID '{def.Id}' in {typeof(T)}");

                byId.Add(def.Id, def);
            }
        }

        public T Get(string id)
        {
            if (!byId.TryGetValue(id, out var def))
                throw new Exception($"{typeof(T).Name} with id '{id}' not found");

            return def;
        }

        public bool TryGet(string id, out T definition)
            => byId.TryGetValue(id, out definition);
    }
}
