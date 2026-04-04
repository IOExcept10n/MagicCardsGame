using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    /// <summary>
    /// Represents a basic, single-layer health implementation.
    /// <br/>
    /// Absorbs damage up to its current health and can be healed.
    /// </summary>
    internal class BaseHealthLayer : IHealthLayer
    {
        /// <summary>
        /// Current health of this layer.
        /// </summary>
        public float Current { get; private set; }

        /// <summary>
        /// Maximum health of this layer.
        /// </summary>
        public float Max { get; private set; }

        /// <summary>
        /// Priority of this layer when applying damage. Base layer has priority 0.
        /// </summary>
        public int Priority => 0;

        /// <summary>
        /// Initializes a new base health layer with the specified maximum health.
        /// </summary>
        /// <param name="max">Maximum health value.</param>
        public BaseHealthLayer(float max)
        {
            Max = max;
            Current = max;
        }

        /// <summary>
        /// Absorbs incoming damage up to the current health.
        /// </summary>
        /// <param name="amount">Amount of incoming damage.</param>
        /// <param name="ctx">Damage context containing type, source, and flags.</param>
        /// <returns>Remaining damage that was not absorbed by this layer.</returns>
        public float AbsorbDamage(float amount, DamageContext ctx)
        {
            float absorbed = Mathf.Min(Current, amount);
            Current -= absorbed;
            return amount - absorbed;
        }

        /// <summary>
        /// Heals this layer by the specified amount, up to the maximum.
        /// </summary>
        /// <param name="amount">Amount to heal.</param>
        /// <returns>Amount of healing left unabsorbed (if any).</returns>
        public float Heal(float amount)
        {
            float healed = Mathf.Min(Max - Current, amount);
            Current += healed;
            return amount - healed;
        }

        /// <summary>
        /// Modifies the maximum health of this layer by the given delta.
        /// <br/>
        /// Optionally adjusts current health by the same delta.
        /// </summary>
        /// <param name="delta">Change in maximum health.</param>
        public void ModifyMax(float delta)
        {
            Max += delta;
            Current += delta; // optional adjustment for current health
        }
    }
}