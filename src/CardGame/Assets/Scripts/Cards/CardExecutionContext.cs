using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards
{
    /// <summary>
    /// Provides all runtime data needed to execute a card.
    /// <br/><br/>
    /// This context is passed to <see cref="Data.CardExecutionDefinition"/> and other subsystems
    /// during card resolution.
    /// </summary>
    public class CardExecutionContext
    {
        /// <summary>
        /// System controlling card block rules.
        /// </summary>
        public CardBlocker BlockSystem { get; set; }

        /// <summary>
        /// Owning card system.
        /// </summary>
        public CardSystem CardSystem { get; set; }

        /// <summary>
        /// System responsible for calculating card cost.
        /// </summary>
        public CardCostSystem CostSystem { get; set; }

        /// <summary>
        /// Optional target destination for cards requiring coordinates.
        /// </summary>
        public Vector2? Destination { get; set; }

        /// <summary>
        /// Reference to the discard pile.
        /// </summary>
        public DiscardPile DiscardPile { get; set; }

        /// <summary>
        /// Effect system for the character executing the card.
        /// </summary>
        public EffectComponent EffectSystem { get; set; }

        /// <summary>
        /// The player's hand collection.
        /// </summary>
        public Hand Hand { get; set; }

        /// <summary>
        /// Mana system used to pay for card costs.
        /// </summary>
        public ManaSystem ManaSystem { get; set; }

        /// <summary>
        /// Deterministic RNG for randomized effects.
        /// </summary>
        public DeterministicRng Rng { get; set; }

        /// <summary>
        /// Gets an instance of the character control lock system to block cards usage.
        /// </summary>
        public CharacterControlLock ControlLock { get; set; }

        /// <summary>
        /// Skill system used for contextual checks or effects.
        /// </summary>
        public ICheckOnlySkillController SkillChecker { get; set; }

        /// <summary>
        /// Character that is executing the card.
        /// </summary>
        public Character Source { get; set; }

        /// <summary>
        /// Target GameObject for the card, if applicable.
        /// </summary>
        public GameObject Target { get; set; }

        /// <summary>
        /// The card instance being executed.
        /// </summary>
        public CardInstance Card { get; set; }

        /// <summary>
        /// An instance of the input target that should handle skill input.
        /// </summary>
        public ISkillInputReceiver SkillInputReceiver { get; set; }

        /// <summary>
        /// Read-only reference to the character's card play history.
        /// </summary>
        public IReadOnlyCardHistory History { get; set; }
    }
}
