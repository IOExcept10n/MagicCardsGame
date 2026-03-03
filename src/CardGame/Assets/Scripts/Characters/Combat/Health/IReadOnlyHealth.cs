namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    /// <summary>
    /// Provides read-only access to a character's health state.
    /// <br/>
    /// Used for UI or systems that need to query health without modifying it.
    /// </summary>
    public interface IReadOnlyHealth
    {
        /// <summary>
        /// Current health value.
        /// </summary>
        float Current { get; }

        /// <summary>
        /// Maximum health value.
        /// </summary>
        float Max { get; }

        /// <summary>
        /// Normalized health value (Current / Max).
        /// </summary>
        float Normalized { get; }
    }
}
