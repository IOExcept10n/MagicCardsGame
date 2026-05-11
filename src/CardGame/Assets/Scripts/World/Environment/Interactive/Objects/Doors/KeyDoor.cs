using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects.Doors
{
    public class KeyDoor : DoorBase
    {
        [SerializeField] private ItemDefinition keyItem;
        [Min(1)][SerializeField] private int keysRequired = 1;

        public override string GetPrompt()
        {
            if (isOpened) return null;
            string keyName = keyItem != null ? keyItem.Title : "ключом";
            return "Нажмите {0}, чтобы открыть (" + keyName + ").";
        }

        public override void Interact(Character player)
        {
            if (isOpened || keyItem == null) return;

            var inventory = player.Get<InventoryComponent>()?.Inventory;
            if (inventory == null) return;

            if (!inventory.Items.Has(keyItem, keysRequired))
            {
                Debug.Log($"Locked. Need {keysRequired}x {keyItem.Title}.");
                return;
            }

            inventory.Items.Remove(keyItem, keysRequired);
            ApplyOpen(animate: true);
        }
    }
}
