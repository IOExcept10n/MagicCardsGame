using System.Collections.Generic;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame
{
    public class ZonePrefab : MonoBehaviour
    {
        private IMovementModifier<MovementStats> slowModifier;
        private IMovementModifier<JumpStats> jumpModifier;
        private readonly HashSet<MovementComponent> affectedMovements = new();

        public void InitializeModifiers(IMovementModifier<MovementStats> speedModifier, IMovementModifier<JumpStats> jumpModifier)
        {
            slowModifier = speedModifier;
            this.jumpModifier = jumpModifier;
        }

        private void Awake()
        {
            transform.localScale = Vector3.one;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var movement = collision.GetComponentInParent<MovementComponent>();
            if (movement == null)
            {
                Debug.LogWarning($"Object {collision.gameObject.name} entered slow zone but has no MovementComponent.");
                return;
            }

            if (!affectedMovements.Add(movement))
                return;

            movement.GetModifierStack<MovementStats>().Add(slowModifier);
            if (movement.SupportsModifiers<JumpStats>())
                movement.GetModifierStack<JumpStats>().Add(jumpModifier);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var movement = collision.GetComponentInParent<MovementComponent>();
            if (movement == null)
            {
                Debug.LogWarning($"Object {collision.gameObject.name} exited slow zone but has no MovementComponent.");
                return;
            }

            if (!affectedMovements.Remove(movement))
                return;

            movement.GetModifierStack<MovementStats>().Remove(slowModifier);
            if (movement.SupportsModifiers<JumpStats>())
                movement.GetModifierStack<JumpStats>().Remove(jumpModifier);
        }

        private void OnDestroy()
        {
            foreach (var movement in affectedMovements)
            {
                if (movement != null)
                {
                    movement.GetModifierStack<MovementStats>().Remove(slowModifier);
                    if (movement.SupportsModifiers<JumpStats>())
                        movement.GetModifierStack<JumpStats>().Remove(jumpModifier);
                }
            }

            affectedMovements.Clear();
        }
    }
}