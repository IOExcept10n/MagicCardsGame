using System.Collections.Generic;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution;

namespace MIDIFrogs.CardGame
{
    public class ZonePrefab : MonoBehaviour
    {
        private IMovementModifier<MovementStats> slowModifier;
        private readonly HashSet<MovementComponent> affectedMovements = new();

        public void InitializeModifier(IMovementModifier<MovementStats> modifier)
        {
            slowModifier = modifier;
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
        }

        private void OnDestroy()
        {
            foreach (var movement in affectedMovements)
            {
                if (movement != null)
                    movement.GetModifierStack<MovementStats>().Remove(slowModifier);
            }

            affectedMovements.Clear();
        }
    }
}