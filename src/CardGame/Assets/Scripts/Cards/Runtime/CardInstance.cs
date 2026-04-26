using System;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    /// <summary>
    /// Represents a runtime instance of a card.
    /// 
    /// This class contains mutable state specific to a single card
    /// during gameplay. It references an immutable <see cref="CardDefinition"/>
    /// that describes static configuration.
    /// </summary>
    /// <remarks>
    /// A CardInstance should never be stored as an asset.
    /// It exists only during active gameplay.
    /// </remarks>
    public class CardInstance
    {
        private bool isBlocked;

        /// <summary>
        /// Static definition describing the card's configuration.
        /// This reference should not change during the lifetime of the instance.
        /// </summary>
        public CardDefinition Definition { get; }

        /// <summary>
        /// Current runtime cost of the card.
        /// 
        /// May differ from <see cref="CardDefinition.Cost"/>
        /// due to modifiers, buffs, debuffs, or temporary effects.
        /// </summary>
        public int RuntimeCost { get; set; }

        /// <summary>
        /// Indicates whether the card instance is one-time use, 
        /// meaning it should be removed from the game
        /// </summary>
        public bool IsOneTimeUse { get; set; }

        /// <summary>
        /// Indicates whether the card is currently blocked
        /// from being played.
        /// 
        /// Changing this value triggers <see cref="BlockStateChanged"/>.
        /// </summary>
        public bool IsBlocked
        {
            get => isBlocked;
            set
            {
                if (isBlocked != value)
                {
                    isBlocked = value;
                    BlockStateChanged?.Invoke(this);
                }
            }
        }

        /// <summary>
        /// Invoked whenever <see cref="IsBlocked"/> changes.
        /// </summary>
        public event Action<CardInstance> BlockStateChanged;

        /// <summary>
        /// Creates a new runtime instance from a card definition.
        /// </summary>
        /// <param name="definition">
        /// Static card definition used as the configuration source.
        /// Must not be null.
        /// </param>
        /// <exception cref="ArgumentNullException">Thrown if definition is null</exception>
        public CardInstance(CardDefinition definition)
        {
            Definition = definition != null ? definition : throw new ArgumentNullException(nameof(definition));
            RuntimeCost = definition.Cost;
        }
    }
}
