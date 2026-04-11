using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    internal class InventoryCardDefinitionProvider : ICardDefinitionProvider
    {
        private readonly ICardInventory inventory;
        private readonly IDefinitionDatabase<CardDefinition> database;

        public InventoryCardDefinitionProvider(
            ICardInventory inventory,
            IDefinitionDatabase<CardDefinition> database)
        {
            this.inventory = inventory;
            this.database = database;
        }

        public CardDefinition Get(CardInstanceId instanceId)
        {
            var card = inventory[instanceId];
            return database.Get(card.DefinitionId);
        }
    }
}
