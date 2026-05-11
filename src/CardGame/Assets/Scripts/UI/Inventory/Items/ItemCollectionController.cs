using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items
{
    public class ItemCollectionController
    {
        private readonly IItemInventory inventory;
        private readonly SelectionController selection;
        private readonly IItemDefinitionProvider provider;

        private ItemCollectionView view;

        public ItemCollectionController(
            IItemInventory inventory,
            SelectionController selection,
            IItemDefinitionProvider provider)
        {
            this.inventory = inventory;
            this.selection = selection;
            this.provider = provider;
        }

        public void Initialize(ItemCollectionView view)
        {
            this.view = view;
            view.Grid.OnItemClicked += OnItemClicked;
            Refresh();
        }

        public void Refresh()
        {
            if (view == null) return;

            var data = inventory.Items.Select(item =>
            {
                var def = provider.Get(item.ItemId);

                return new ItemVM
                {
                    ItemId = item.ItemId,
                    Name = def.Title,
                    Icon = def.Icon,
                    Count = item.Count,
                    IsSelected = selection.IsSelected(item),
                };
            });

            view.Grid.SetData(data);
        }

        private void OnItemClicked(string itemId)
        {
            var item = inventory.Items.First(x => x.ItemId == itemId);
            selection.Select(item);
        }
    }
}
