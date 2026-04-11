using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels
{
    public struct CardItemVM
    {
        public CardInstanceId Id;
        public CardDefinition Definition;
        public bool IsSelected;
        public bool IsInDeck;
    }
}
