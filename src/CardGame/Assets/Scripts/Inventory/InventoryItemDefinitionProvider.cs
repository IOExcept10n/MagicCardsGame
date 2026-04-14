using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    internal class InventoryItemDefinitionProvider : IItemDefinitionProvider
    {
        private readonly IDefinitionDatabase<ItemDefinition> database;

        public InventoryItemDefinitionProvider(IDefinitionDatabase<ItemDefinition> database)
        {
            this.database = database;
        }

        public ItemDefinition Get(string instanceId) => database.Get(instanceId);
    }
}
