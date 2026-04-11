using System;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items.View
{
    public class ItemGridView : GridView<ItemVM, ItemView>
    {
        public event Action<string> OnItemClicked;

        protected override void Bind(ItemView item, ItemVM data)
        {
            item.Bind(data);
            item.OnClicked += OnItemClicked;
        }
    }
}
