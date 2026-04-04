using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    /// <summary>
    /// Represents an object that can take damage and be affected by combat interactions.
    /// </summary>
    public interface IDestructible
    {
        /// <summary>
        /// Applies damage to the object based on the provided <see cref="DamageContext"/>.
        /// </summary>
        /// <param name="damage">Information about the damage being applied.</param>
        void ApplyDamage(DamageContext damage);
    }
}
