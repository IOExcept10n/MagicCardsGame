using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    /// <summary>
    /// Bitmask flags used to describe additional properties of a card.
    /// Multiple tags can be combined using bitwise operations.
    /// </summary>
    /// <example>
    /// <see cref="Melee"/> | <see cref="Fire"/>
    /// </example>
    [Serializable]
    [Flags]
    public enum CardTags
    {
        /// <summary>
        /// No tags assigned.
        /// </summary>
        None = 0,

        // Example predefined tags (can be changed at any moment)

        /// <summary>
        /// Card performs melee-based interaction.
        /// </summary>
        Melee = 1 << 0,

        /// <summary>
        /// Card performs ranged interaction.
        /// </summary>
        Ranged = 1 << 1,

        /// <summary>
        /// Card applies fire-related effects.
        /// </summary>
        Fire = 1 << 2,

        /// <summary>
        /// Card applies ice-related effects.
        /// </summary>
        Ice = 1 << 3,

        /// <summary>
        /// Card affects multiple targets.
        /// </summary>
        Area = 1 << 4,
    }
}
