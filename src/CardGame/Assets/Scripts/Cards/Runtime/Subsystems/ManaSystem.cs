using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Manages a character's mana pool for card costs.
    /// </summary>
    public class ManaSystem
    {
        /// <summary>
        /// Current amount of available mana.
        /// </summary>
        public int Current { get; private set; }

        /// <summary>
        /// Maximum allowed mana.
        /// </summary>
        public int Max { get; private set; }

        /// <summary>
        /// Initializes the mana system with a specified maximum.
        /// <br/>
        /// Sets current mana equal to the maximum.
        /// </summary>
        /// <param name="max">Maximum mana to initialize.</param>
        public void Initialize(int max)
        {
            Max = max;
            Current = max;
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
            Current = Math.Min(Current + amount, Max);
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
