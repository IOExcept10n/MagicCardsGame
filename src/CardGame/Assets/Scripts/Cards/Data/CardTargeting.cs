using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    /// <summary>
    /// Defines how the card selects or applies targets.
    /// This value determines which targeting workflow
    /// should be used by the input system.
    /// </summary>
    [Serializable]
    public enum CardTargeting
    {
        /// <summary>
        /// No targeting required or undefined targeting mode.
        /// </summary>
        None,

        /// <summary>
        /// Executes immediately without manual targeting.
        /// </summary>
        Instant,

        /// <summary>
        /// Requires directional input (player-related normalized vector).
        /// </summary>
        Directional,

        /// <summary>
        /// Requires selecting a position in world space.
        /// </summary>
        Point,

        /// <summary>
        /// Requires selecting a specific entity.
        /// </summary>
        Entity,
    }
}
