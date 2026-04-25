using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public interface IItemDefinitionProvider
    {
        ItemDefinition Get(string itemId);
    }
}
