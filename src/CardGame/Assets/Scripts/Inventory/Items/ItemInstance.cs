namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items
{
    public readonly struct ItemInstance
    {
        public readonly string ItemId;
        public readonly int Count;

        public ItemInstance(string itemId, int count)
        {
            ItemId = itemId;
            Count = count;
        }
    }
}
