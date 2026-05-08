using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Overlay;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects
{
    public class CollectibleItem : InteractiveObject
    {
        [SerializeField] private ItemDefinition item;
        [Min(1)][SerializeField] private int amount = 1;
        [SerializeField] private bool autoCollectOnTouch = true;
        [SerializeField] private GameObject visuals;
        [SerializeField] private Collider2D pickupCollider;

        private bool collected;

        public override int Priority => 1;
        public override bool CanInteract(Character player) => !collected;
        public override string GetPrompt() => collected ? null : "{0} to pick up.";

        public override void Interact(Character player) => Pickup(player);

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!autoCollectOnTouch || collected) return;
            if (!other.TryGetComponent<Character>(out var c)) return;
            if (c.TargetLayers != TargetLayers.Player) return;
            Pickup(c);
        }

        private void Pickup(Character player)
        {
            if (collected || item == null || player == null) return;

            var inventoryComponent = player.Get<InventoryComponent>();
            if (inventoryComponent?.Inventory == null) return;

            collected = true;
            inventoryComponent.Inventory.Items.Add(item, amount);
            RewardPopup.Show(transform.position, new[] { item.Icon });

            if (visuals != null) visuals.SetActive(false);
            if (pickupCollider != null) pickupCollider.enabled = false;
        }

        public override ObjectState CaptureState() => new()
        {
            isOpened = collected,
            isActive = gameObject.activeSelf,
        };

        public override void RestoreState(ObjectState state)
        {
            if (state == null || !state.isOpened) return;
            collected = true;
            if (visuals != null) visuals.SetActive(false);
            if (pickupCollider != null) pickupCollider.enabled = false;
        }
    }
}
