using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Overlay;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Loot;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;
using ExternalChest = Cainos.PixelArtPlatformer_VillageProps.Chest;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects
{
    [RequireComponent(typeof(ExternalChest))]
    public class Chest : InteractiveObject
    {
        [SerializeField] private LootTable loot = new();
        [SerializeField] private Transform popupAnchor;

        private ExternalChest visual;
        private bool isOpened;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (visual == null) visual = GetComponent<ExternalChest>();
        }

        public override int Priority => 10;
        public override bool CanInteract(Character player) => !isOpened;
        public override string GetPrompt() => isOpened ? null : "{0} to open chest.";

        public override void Interact(Character player)
        {
            if (isOpened) return;
            isOpened = true;

            if (visual == null) visual = GetComponent<ExternalChest>();
            if (visual != null) visual.Open();

            var inventoryComponent = player.Get<InventoryComponent>();
            if (inventoryComponent?.Inventory != null)
                loot.GrantTo(inventoryComponent.Inventory);

            Vector3 origin = popupAnchor != null ? popupAnchor.position : transform.position;
            RewardPopup.Show(origin, loot.Icons);
        }

        public override ObjectState CaptureState() => new()
        {
            isOpened = isOpened,
            isActive = gameObject.activeSelf,
        };

        public override void RestoreState(ObjectState state)
        {
            if (state == null || !state.isOpened) return;
            isOpened = true;

            if (visual == null) visual = GetComponent<ExternalChest>();
            if (visual == null) return;

            visual.IsOpened = true;
            if (visual.animator != null)
                visual.animator.Update(10f);
        }
    }
}
