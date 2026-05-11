using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Traps.Modifiers;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Traps
{
    public class MudTrap : TrapBase
    {
        [Range(0.1f, 1f)][SerializeField] private float speedMultiplier = 0.5f;
        [Range(0.1f, 1f)][SerializeField] private float accelerationMultiplier = 0.6f;
        [Range(0.1f, 1f)][SerializeField] private float jumpHeightMultiplier = 0.7f;

        private readonly Dictionary<Character, AttachedSlow> attached = new();
        private readonly Dictionary<Character, Action> deathHandlers = new();

        protected override void OnActivate(Character target)
        {
            if (attached.ContainsKey(target)) return;

            var movement = target.Movement;
            if (movement == null) return;

            MudSlowMovementModifier moveMod = null;
            MudSlowJumpModifier jumpMod = null;

            if (movement.SupportsModifiers<MovementStats>())
            {
                moveMod = new MudSlowMovementModifier(speedMultiplier, accelerationMultiplier);
                movement.GetModifierStack<MovementStats>().Add(moveMod);
            }
            if (movement.SupportsModifiers<JumpStats>())
            {
                jumpMod = new MudSlowJumpModifier(jumpHeightMultiplier);
                movement.GetModifierStack<JumpStats>().Add(jumpMod);
            }

            attached[target] = new AttachedSlow(moveMod, jumpMod);

            if (target.Lifecycle != null)
            {
                Action onDeath = () => Detach(target);
                target.Lifecycle.OnDeath += onDeath;
                deathHandlers[target] = onDeath;
            }
        }

        protected override void OnDeactivate(Character target) => Detach(target);

        private void Detach(Character target)
        {
            if (target == null) return;
            if (!attached.TryGetValue(target, out var slow)) return;
            attached.Remove(target);

            if (deathHandlers.TryGetValue(target, out var handler))
            {
                if (target.Lifecycle != null) target.Lifecycle.OnDeath -= handler;
                deathHandlers.Remove(target);
            }

            var movement = target.Movement;
            if (movement == null) return;

            if (slow.Move != null && movement.SupportsModifiers<MovementStats>())
                movement.GetModifierStack<MovementStats>().Remove(slow.Move);
            if (slow.Jump != null && movement.SupportsModifiers<JumpStats>())
                movement.GetModifierStack<JumpStats>().Remove(slow.Jump);
        }

        private void OnDisable()
        {
            foreach (var character in new List<Character>(attached.Keys))
                Detach(character);
        }

        private readonly struct AttachedSlow
        {
            public readonly MudSlowMovementModifier Move;
            public readonly MudSlowJumpModifier Jump;

            public AttachedSlow(MudSlowMovementModifier move, MudSlowJumpModifier jump)
            {
                Move = move;
                Jump = jump;
            }
        }
    }
}
