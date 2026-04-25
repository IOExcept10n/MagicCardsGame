using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Mana
{
    /// <summary>
    /// Manages a character's mana pool for card costs.
    /// </summary>
    public class ManaSystem : CharacterComponent
    {
        [SerializeField] private ManaParameters parameters;

        /// <summary>
        /// Current amount of available mana.
        /// </summary>
        public int Current { get; private set; }

        /// <summary>
        /// Maximum allowed mana.
        /// </summary>
        public int Max { get; private set; }

        /// <inheritdoc/>
        public override void Initialize(Character character)
        {
            base.Initialize(character);
            Current = Max = parameters.MaxMana;
            BroadcastEvent<ManaRestoredEvent>(new(gameObject, parameters.MaxMana));
        }

        /// <summary>
        /// Attempts to spend a given amount of mana.
        /// </summary>
        /// <param name="amount">Amount of mana to spend.</param>
        /// <returns>
        /// True if mana was successfully spent, or if amount is zero or negative; otherwise false.
        /// </returns>
        public bool TrySpend(int amount)
        {
            if (amount <= 0)
                return true;

            if (Current < amount)
                return false;

            Current -= amount;
            BroadcastEvent<ManaSpentEvent>(new(gameObject, amount));
            return true;
        }

        /// <summary>
        /// Restores a specified amount of mana.
        /// <br/>
        /// Current mana will not exceed <see cref="Max"/>.
        /// </summary>
        /// <param name="amount">Amount of mana to restore.</param>
        public void Restore(int amount)
        {
            int restoredAmount = Math.Min(Current + amount, Max);
            int delta = restoredAmount - Current;
            Current = restoredAmount;
            BroadcastEvent<ManaRestoredEvent>(new(gameObject, delta));
        }

        /// <summary>
        /// Increases the maximum mana by the given amount.
        /// <br/>
        /// Current mana is clamped to the new maximum if necessary.
        /// </summary>
        /// <param name="amount">Amount to increase maximum mana by.</param>
        public void AddMax(int amount)
        {
            Max += amount;
            Current = Math.Min(Current, Max);
        }

        /// <summary>
        /// Sets the current mana to a specific value.
        /// <br/>
        /// Value is clamped between 0 and <see cref="Max"/>.
        /// </summary>
        /// <param name="value">Desired current mana value.</param>
        public void Set(int value)
        {
            Current = Math.Clamp(value, 0, Max);
        }
    }
}
