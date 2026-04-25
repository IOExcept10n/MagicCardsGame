using System;
using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck
{
    public class DeckController
    {
        private readonly IInventory inventory;
        private readonly IDeckValidator validator;
        private IDeckBuilder deckBuilder;

        private readonly HashSet<CardInstanceId> deck;

        public event Action OnDeckChanged;

        public DeckController(IInventory inventory, IDeckValidator validator, IDeckBuilder deckBuilder)
        {
            this.inventory = inventory;
            this.validator = validator;
            this.deckBuilder = deckBuilder;

            deck = inventory.ActiveDeck.ToHashSet();
        }

        public bool Contains(CardInstanceId id) => deck.Contains(id);

        public void Toggle(CardInstanceId id)
        {
            if (deck.Contains(id))
                deck.Remove(id);
            else
                deck.Add(id);

            OnDeckChanged?.Invoke();
        }

        public bool IsValid()
        {
            return validator.Validate(deck, inventory.Cards);
        }

        public void Apply()
        {
            deckBuilder.TrySetDeck(deck.ToList());
        }

        public IReadOnlyCollection<CardInstanceId> GetCards() => deck;
    }
}
