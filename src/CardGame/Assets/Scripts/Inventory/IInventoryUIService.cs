namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public interface IInventoryUIService
    {
        void Open();
        void Close();
        bool IsOpen { get; }
    }
}
