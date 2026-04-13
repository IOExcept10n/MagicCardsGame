using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public interface IInventory
    {
        ICardInventory Cards { get; }
        IItemInventory Items { get; }
        IReadOnlyList<CardInstanceId> ActiveDeck { get; }

        bool TrySetDeck(IReadOnlyCollection<CardInstanceId> deck, IDeckValidator validator);

        void ResetDeck(IEnumerable<CardInstanceId> deck);
    }
}
