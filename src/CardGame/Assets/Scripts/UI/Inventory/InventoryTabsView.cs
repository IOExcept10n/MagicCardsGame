using System;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.InventoryUI
{
    public class InventoryTabsView : MonoBehaviour
    {
        [SerializeField] private Button cardsButton;
        [SerializeField] private Button deckButton;
        [SerializeField] private Button itemsButton;

        public event Action<InventoryTab> OnTabSelected;

        private void Awake()
        {
            cardsButton.onClick.AddListener(() => OnTabSelected?.Invoke(InventoryTab.Cards));
            deckButton.onClick.AddListener(() => OnTabSelected?.Invoke(InventoryTab.Deck));
            itemsButton.onClick.AddListener(() => OnTabSelected?.Invoke(InventoryTab.Items));
        }
    }
}