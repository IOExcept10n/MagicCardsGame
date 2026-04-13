using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards
{
    public interface ICardInventory
    {
        IReadOnlyCollection<InventoryCard> Cards { get; }
        InventoryCard this[CardInstanceId instanceId] { get; }

        InventoryCard Add(CardDefinition definition);
        bool Contains(CardDefinition definition);
        int Count(CardDefinition definition);
        bool Remove(CardInstanceId instanceId);
        void Clear();
        void Reset(IEnumerable<InventoryCard> cards);
    }
}
