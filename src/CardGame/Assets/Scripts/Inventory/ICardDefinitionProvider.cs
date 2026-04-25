using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public interface ICardDefinitionProvider
    {
        CardDefinition Get(CardInstanceId instanceId);
    }
}
