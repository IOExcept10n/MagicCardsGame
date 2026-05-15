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

            var deckGrid = new DeckGridController(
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

            var itemPreview = new ItemPreviewController(itemDefinitionProvider);

            inventoryController = new InventoryController(
                deck,
                selection,
                cardGrid,
                deckGrid,
                items,
                cardPreview,
                itemPreview);

            inventoryController.Initialize(view);

            inventoryUIService = new(inventoryController, view);
        }


        public void CheckInputs()
        {
            if (interactionInputAdapter.InventoryPressed)
            {
                Debug.Log("Input: InventoryPressed true");
                if (inventoryUIService.IsOpen)
                {
                    Debug.Log("Inventory is open -> closing");
                    inventoryUIService.Close();
                }
                else if (SafeZoneService.IsInSafeZone)
                {
                    Debug.Log("Not open and in safe zone -> opening inventory");
                    inventoryUIService.Open();
                }
                else
                {
                    Debug.Log("Not open and NOT in safe zone -> no action");
                }
            }

            if (interactionInputAdapter.PausePressed || interactionInputAdapter.BackPressed)
            {
                Debug.Log($"Input: PausePressed={interactionInputAdapter.PausePressed}, BackPressed={interactionInputAdapter.BackPressed} -> closing inventory");
                inventoryUIService.Close();
            }

            if (interactionInputAdapter.PrevTabPressed)
            {
                Debug.Log("Input: PrevTabPressed -> PrevTab()");
                inventoryController.PrevTab();
            }

            if (interactionInputAdapter.NextTabPressed)
            {
                Debug.Log("Input: NextTabPressed -> NextTab()");
                inventoryController.NextTab();
            }
        }

        public void Open() => inventoryUIService?.Open();

        public void RequestClose() => inventoryUIService.Close();
    }
}
