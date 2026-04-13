using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    class Inventory : IInventory
    {
        private readonly List<CardInstanceId> activeDeck = new();

        public Inventory()
        {
            Cards = new CardInventory();
            Items = new ItemInventory();
        }

        public ICardInventory Cards { get; }

        public IItemInventory Items { get; }

        public IReadOnlyList<CardInstanceId> ActiveDeck => activeDeck;

        public bool TrySetDeck(IReadOnlyCollection<CardInstanceId> deck, IDeckValidator validator)
        {
            if (validator.Validate(deck, Cards))
            {
                activeDeck.Clear();
                activeDeck.AddRange(deck);
                return true;
            }
            return false;
        }

        public void ResetDeck(IEnumerable<CardInstanceId> deck)
        {
            activeDeck.Clear();
            activeDeck.AddRange(deck);
        }
    }
}
