using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects.Doors
{
    public abstract class DoorBase : InteractiveObject
    {
        [SerializeField] protected Collider2D blockingCollider;
        [SerializeField] protected GameObject closedVisual;
        [SerializeField] protected GameObject openedVisual;
        [SerializeField] protected Animator animator;
        [SerializeField] protected string openTrigger = "Open";

        protected bool isOpened;

        public override int Priority => 5;
        public override bool CanInteract(Character player) => !isOpened;

        public override ObjectState CaptureState() => new()
        {
            isOpened = isOpened,
            isActive = gameObject.activeSelf,
        };

        public override void RestoreState(ObjectState state)
        {
            if (state == null || !state.isOpened) return;
            ApplyOpen(animate: false);
        }

        protected void ApplyOpen(bool animate)
        {
            isOpened = true;
            if (blockingCollider != null) blockingCollider.enabled = false;
            if (closedVisual != null) closedVisual.SetActive(false);
            if (openedVisual != null) openedVisual.SetActive(true);

            if (animator != null)
            {
                if (animate && !string.IsNullOrEmpty(openTrigger))
                    animator.SetTrigger(openTrigger);
                else if (!animate)
                    animator.Update(10f);
            }
        }
    }
}
