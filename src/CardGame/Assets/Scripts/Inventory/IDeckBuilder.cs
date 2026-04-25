using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public interface IDeckBuilder
    {
        bool TrySetDeck(IReadOnlyCollection<CardInstanceId> cards);
    }
}
