namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards
{
    public class InventoryCard
    {
        public InventoryCard(string definitionId)
        {
            DefinitionId = definitionId;
            InstanceId = CardInstanceId.Create();
        }

        public InventoryCard(string definitionId, CardInstanceId instanceId) : this(definitionId)
        {
            InstanceId = instanceId;
        }

        public string DefinitionId { get; }
        public CardInstanceId InstanceId { get; }
    }
}
