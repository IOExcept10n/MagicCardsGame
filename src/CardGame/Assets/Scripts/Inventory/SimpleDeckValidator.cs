using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public class SimpleDeckValidator : IDeckValidator
    {
        public bool Validate(IReadOnlyCollection<CardInstanceId> deck, ICardInventory inventory) => deck.All(x => inventory.Cards.Any(y => y.InstanceId == x));
    }
}
