using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Loot;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment
{
    public class Destructible : SaveableBehaviour, IDestructible
    {
        [SerializeField] private float maxHealth = 10f;
        [SerializeField] private GameObject aliveVisual;
        [SerializeField] private GameObject destructedVisual;
        [SerializeField] private Collider2D blockingCollider;
        [SerializeField] private LootTable drops = new();
        [SerializeField] private Transform popupAnchor;
        [SerializeField] private bool destroyOnBreak;

        private float currentHealth;
        private bool destructed;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void ApplyDamage(DamageContext damage)
        {
            if (destructed) return;
            currentHealth -= damage.Amount;
            if (currentHealth <= 0f)
            {
                Character killerCharacter = null;
                if (damage.Source != null)
                    killerCharacter = damage.Source.GetComponentInParent<Character>();
                Break(killerCharacter);
            }
        }

        private void Break(Character killer)
        {
            destructed = true;
            ApplyVisualState();

            if (killer != null)
            {
                var inventoryComponent = killer.Get<InventoryComponent>();
                if (inventoryComponent?.Inventory != null)
                {
                    drops?.GrantTo(inventoryComponent.Inventory);
                    Vector3 origin = popupAnchor != null ? popupAnchor.position : transform.position;
                    if (drops != null) Rewards.Show(origin, drops.Icons);
                }
            }

            if (destroyOnBreak) Destroy(gameObject);
        }

        private void ApplyVisualState()
        {
            if (aliveVisual != null) aliveVisual.SetActive(!destructed);
            if (destructedVisual != null) destructedVisual.SetActive(destructed);
            if (blockingCollider != null && destructed) blockingCollider.enabled = false;
        }

        public override ObjectState CaptureState() => new()
        {
            isOpened = destructed,
            isActive = gameObject.activeSelf,
        };

        public override void RestoreState(ObjectState state)
        {
            if (state == null || !state.isOpened) return;
            destructed = true;
            ApplyVisualState();
            if (destroyOnBreak) Destroy(gameObject);
        }
    }
}
