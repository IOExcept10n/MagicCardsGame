using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items
{
    public interface IItemInventory
    {
        IEnumerable<ItemInstance> Items { get; }
        void Add(ItemDefinition definition, int amount = 1);
        int GetCount(ItemDefinition definition);
        bool Has(ItemDefinition definition, int amount = 1);
        bool Remove(ItemDefinition definition, int amount = 1);
        void Clear();
        void Reset(IEnumerable<ItemInstance> items);
    }
}
