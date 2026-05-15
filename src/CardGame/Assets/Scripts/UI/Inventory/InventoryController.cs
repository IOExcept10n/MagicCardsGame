using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory
{
    public class InventoryController
    {
        private readonly DeckController deck;
        private readonly SelectionController selection;

        private readonly CardGridController cardGrid;
        private readonly DeckGridController deckGrid;
        private readonly ItemCollectionController items;
        private readonly CardPreviewController cardPreview;
        private readonly ItemPreviewController itemPreview;

        private InventoryView view;
        private InventoryTab currentTab;

        public InventoryController(
            DeckController deck,
            SelectionController selection,
            CardGridController cardGrid,
            DeckGridController deckGrid,
            ItemCollectionController items,
            CardPreviewController cardPreview,
            ItemPreviewController itemPreview)
        {
            this.deck = deck;
            this.selection = selection;
            this.cardGrid = cardGrid;
            this.deckGrid = deckGrid;
            this.items = items;
            this.cardPreview = cardPreview;
            this.itemPreview = itemPreview;
        }

        public void Initialize(InventoryView view)
        {
            this.view = view;

            view.Tabs.OnTabSelected += OnTabChanged;

            cardGrid.Initialize(view.CardCollectionView.Grid);
            deckGrid.Initialize(view.DeckView.Grid);
            items.Initialize(view.ItemCollectionView);
            cardPreview.Initialize(selection, view.CardPreview);
            itemPreview.Initialize(selection, view.ItemPreview);

            OnTabChanged(InventoryTab.Cards);
        }

        private void OnTabChanged(InventoryTab tab)
        {
            selection.Clear();
            currentTab = tab;
            view.ShowTab(tab);
            RefreshTab(tab);
        }

        public void OnOpen()
        {
            selection.Clear();
            view.Open();
            currentTab = InventoryTab.Cards;
            view.ShowTab(InventoryTab.Cards);
            RefreshTab(InventoryTab.Cards);
        }

        public bool CanClose() => deck.IsValid();

        public void OnClose()
        {
            view.Close();
            deck.Apply();
        }

        public void NextTab()
        {
            currentTab = (InventoryTab)(((int)currentTab + 1) % 3);
            view.ShowTab(currentTab);
            RefreshTab(currentTab);
        }

        public void PrevTab()
        {
            currentTab = (InventoryTab)(((int)currentTab + 2) % 3);
            view.ShowTab(currentTab);
            RefreshTab(currentTab);
        }

        private void RefreshTab(InventoryTab tab)
        {
            switch (tab)
            {
                case InventoryTab.Cards:
                    cardGrid.Refresh();
                    break;
                case InventoryTab.Deck:
                    deckGrid.Refresh();
                    break;
                case InventoryTab.Items:
                    items.Refresh();
                    break;
            }
        }
    }
}
