namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    /// <summary>
    /// Represents an object that can be healed.
    /// </summary>
    public interface IHealable
    {
        /// <summary>
        /// Heals the object by the specified amount.
        /// </summary>
        /// <param name="amount">Amount of health to restore.</param>
        void Heal(float amount);
    }
}
