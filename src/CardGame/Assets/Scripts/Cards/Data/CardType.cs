using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    /// <summary>
    /// Defines the high-level functional category of a card.
    /// Used for filtering, rule evaluation, and UI grouping.
    /// </summary>
    [Serializable]
    public enum CardType
    {
        /// <summary>
        /// Undefined card type.
        /// Should generally not be used in production assets except empty card type filters.
        /// </summary>
        None,

        /// <summary>
        /// Card primarily focused on dealing damage.
        /// </summary>
        Attack,

        /// <summary>
        /// Card primarily focused on mitigation or protection.
        /// </summary>
        Defense,

        /// <summary>
        /// Card that applies movement, maneuvers, combo or mechanical effects.
        /// </summary>
        Technique,

        /// <summary>
        /// Rare or unique card with special mechanics.
        /// </summary>
        Special,
    }
}
