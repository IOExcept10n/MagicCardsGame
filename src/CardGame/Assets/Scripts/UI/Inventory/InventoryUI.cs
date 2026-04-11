using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private InventoryView view;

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
            playerInventory.BindUI(inventoryUIService);
        }

        void Update()
        {
            if (Gamepad.current is { } gamepad)
            {
                if (gamepad.buttonEast.wasPressedThisFrame)
                    inventoryUIService.Close();
                if (gamepad.leftShoulder.wasPressedThisFrame)
                    inventoryController.PrevTab();
                if (gamepad.rightShoulder.wasPressedThisFrame)
                    inventoryController.NextTab();
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                inventoryUIService.Close();
        }

        public void RequestClose() => inventoryUIService.Close();
    }
}
