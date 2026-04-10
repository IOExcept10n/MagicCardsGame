using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public interface IDeckValidator
    {
        bool Validate(IReadOnlyCollection<CardInstanceId> deck, ICardInventory inventory);
    }
}
