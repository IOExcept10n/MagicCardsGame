using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    internal class DeckValidator : IDeckValidator
    {
        private readonly IDefinitionDatabase<CardDefinition> cardDatabase;

        public DeckValidator(IDefinitionDatabase<CardDefinition> cardDatabase)
        {
            this.cardDatabase = cardDatabase;
        }

        public bool Validate(IReadOnlyCollection<CardInstanceId> deck, ICardInventory inventory)
        {
            if (deck.Count < 10 || deck.Count > 30)
                return false;

            return deck.Any(x => cardDatabase.Get(inventory[x].DefinitionId).Type == CardType.Attack);
        }
    }
}
