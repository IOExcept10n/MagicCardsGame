using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.InventoryUI;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory
{
    public class InventoryView : MonoBehaviour
    {
        [Header("Tabs")]
        [SerializeField] private InventoryTabsView tabs;

        [Header("Panels")]
        [SerializeField] private GameObject cardsPanel;
        [SerializeField] private GameObject deckPanel;
        [SerializeField] private GameObject itemsPanel;

        [Header("Content")]
        [SerializeField] private CardCollectionView cardCollectionView;
        [SerializeField] private DeckCollectionView deckView;
        [SerializeField] private ItemCollectionView itemCollectionView;

        [Header("Preview")]
        [SerializeField] private CardPreviewView cardPreview;
        [SerializeField] private ItemPreviewView itemPreview;

        public InventoryTabsView Tabs => tabs;

        public CardCollectionView CardCollectionView => cardCollectionView;
        public DeckCollectionView DeckView => deckView;
        public ItemCollectionView ItemCollectionView => itemCollectionView;

        public CardPreviewView CardPreview => cardPreview;
        public ItemPreviewView ItemPreview => itemPreview;

        public void ShowTab(InventoryTab tab)
        {
            cardPreview.Hide();
            itemPreview.Hide();
            cardsPanel.SetActive(tab == InventoryTab.Cards);
            deckPanel.SetActive(tab == InventoryTab.Deck);
            itemsPanel.SetActive(tab == InventoryTab.Items);
        }

        public void Open() => gameObject.SetActive(true);
        public void Close() => gameObject.SetActive(false);
    }

    public enum InventoryTab
    {
        Cards,
        Deck,
        Items
    }
}
