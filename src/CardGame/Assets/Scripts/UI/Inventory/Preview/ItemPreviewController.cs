using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview
{
    public class ItemPreviewController
    {
        private readonly IItemDefinitionProvider provider;

        private ItemPreviewView view;

        public ItemPreviewController(
            IItemDefinitionProvider provider)
        {
            this.provider = provider;
        }

        public void Initialize(
            SelectionController selection,
            ItemPreviewView view)
        {
            this.view = view;

            selection.OnItemSelected += OnItemSelected;
        }

        private void OnItemSelected(ItemInstance item)
        {
            if (string.IsNullOrEmpty(item.ItemId))
            {
                view.Clear();
                return;
            }

            var def = provider.Get(item.ItemId);
            view.Show(new ItemVM
            {
                ItemId = item.ItemId,
                Name = def.Title,
                Icon = def.Icon,
                Count = item.Count
            });
        }
    }
}
