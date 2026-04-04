using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    /// <summary>
    /// Represents a single layer of health (e.g., shield, armor, or base health).
    /// <br/>
    /// Interface used by health systems to manage layered damage absorption.
    /// </summary>
    public interface IHealthLayer : IModifier
    {
        /// <summary>
        /// Current health of this layer.
        /// </summary>
        float Current { get; }

        /// <summary>
        /// Maximum health of this layer.
        /// </summary>
        float Max { get; }

        /// <summary>
        /// Priority of this layer when applying damage (lower values absorb damage first).
        /// </summary>
        int Priority { get; }

        /// <summary>
        /// Applies incoming damage to this layer.
        /// </summary>
        /// <param name="amount">Amount of damage.</param>
        /// <param name="ctx">Damage context containing type, source, and flags.</param>
        /// <returns>Remaining damage that was not absorbed by this layer.</returns>
        float AbsorbDamage(float amount, DamageContext ctx);

        /// <summary>
        /// Heals this layer by a specified amount.
        /// </summary>
        /// <param name="amount">Amount to heal.</param>
        /// <returns>Amount of healing left unabsorbed (if any).</returns>
        float Heal(float amount);
    }
}
