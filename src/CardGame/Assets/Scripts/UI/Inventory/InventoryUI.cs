using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private InventoryView view;
        [SerializeField] private PlayerInteractionInputAdapter interactionInputAdapter;

        private InventoryController inventoryController;
        private InventoryUIService inventoryUIService;

        public void Initialize(InventoryComponent playerInventory)
        {
            var inventory = playerInventory.Inventory;
            var definitionProvider = playerInventory.CardDefinitionProvider;
            var itemDefinitionProvider = playerInventory.ItemDefinitionProvider;

            var selection = new SelectionController();

            var deck = new DeckController(inventory, playerInventory.DeckValidator, playerInventory);

            var cardGrid = new CardGridController(
                inventory.Cards,
                definitionProvider,
                deck,
                selection);

            var items = new ItemCollectionController(
                inventory.Items,
                selection,
                itemDefinitionProvider);

            var cardPreview = new CardPreviewController(
                definitionProvider,
                deck);

            inventoryController = new InventoryController(
                deck,
                selection,
                cardGrid,
                items,
                cardPreview);

            inventoryController.Initialize(view);

            inventoryUIService = new(inventoryController, view);
        }

        public void CheckInputs()
        {
            if (interactionInputAdapter.InventoryPressed)
            {
                if (inventoryUIService.IsOpen)
                    inventoryUIService.Close();
                else if (SafeZoneService.IsInSafeZone)
                    inventoryUIService.Open();
            }

            if (interactionInputAdapter.PausePressed || interactionInputAdapter.BackPressed)
            {
                inventoryUIService.Close();
            }

            if (interactionInputAdapter.PrevTabPressed)
                inventoryController.PrevTab();
            if (interactionInputAdapter.NextTabPressed)
                inventoryController.NextTab();
        }

        public void RequestClose() => inventoryUIService.Close();
    }
}
