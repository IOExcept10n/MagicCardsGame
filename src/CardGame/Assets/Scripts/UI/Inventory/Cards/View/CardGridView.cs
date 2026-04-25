using System;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards.View
{
    public class CardGridView : GridView<CardItemVM, CardItemView>
    {
        public event Action<CardInstanceId> OnCardClicked;

        protected override void Bind(CardItemView item, CardItemVM data)
        {
            item.Bind(data);
            item.OnClicked += OnCardClicked;
        }
    }
}
