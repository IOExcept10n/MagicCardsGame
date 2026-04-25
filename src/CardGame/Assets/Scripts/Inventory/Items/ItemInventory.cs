using System.Collections.Generic;
using System.Linq;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items
{
    public class ItemInventory : IItemInventory
    {
        private readonly Dictionary<string, int> items = new();

        public IEnumerable<ItemInstance> Items => items.Select(x => new ItemInstance(x.Key, x.Value));

        public int GetCount(ItemDefinition definition)
            => items.TryGetValue(definition.Id, out var count) ? count : 0;

        public void Add(ItemDefinition definition, int amount = 1)
        {
            string id = definition.Id;
            if (!items.ContainsKey(id))
                items[id] = 0;

            items[id] += amount;
        }

        public bool Remove(ItemDefinition definition, int amount = 1)
        {
            string id = definition.Id;

            if (!items.TryGetValue(id, out var count) || count < amount)
                return false;

            items[id] -= amount;

            if (items[id] == 0)
                items.Remove(id);

            return true;
        }

        public bool Has(ItemDefinition definition, int amount = 1)
            => GetCount(definition) >= amount;

        public void Clear() => items.Clear();

        public void Reset(IEnumerable<ItemInstance> items)
        {
            this.items.Clear();
            foreach (var item in items)
                this.items.Add(item.ItemId, item.Count);
        }
    }
}
