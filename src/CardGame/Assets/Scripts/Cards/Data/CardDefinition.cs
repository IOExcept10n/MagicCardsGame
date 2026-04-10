using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    /// <summary>
    /// Represents a full data definition of a card in the game.
    /// 
    /// This ScriptableObject acts as a static configuration container
    /// that defines visual presentation, balance parameters,
    /// targeting rules, tags, and execution behavior of a card.
    /// </summary>
    /// <remarks>
    /// CardDefinition should contain no runtime state.
    /// It is intended to be reused across multiple card instances.
    /// </remarks>
    [CreateAssetMenu(menuName = "Cards/Card Definition")]
    public class CardDefinition : ScriptableObject, IDefinition
    {
        #region General Info

        [Header("General Info")]

        [SerializeField]
        [Tooltip("Unique identifier of the card. Must be unique across the entire card database.")]
        private string id;

        [SerializeField]
        [Tooltip("Display name of the card shown in UI.")]
        private string title;

        [SerializeField]
        [Tooltip("Visual icon representing the card in UI (hand, deck, tooltips, etc.).")]
        private Sprite icon;

        [SerializeField]
        [Tooltip("High-level classification of the card (e.g., Attack, Defense, Tecnique, Special).")]
        private CardType type;

        [SerializeField]
        [TextArea(5, 10)]
        [Tooltip("Detailed card description that tells how card works.")]
        private string description;

        #endregion


        #region Balance

        [Header("Balance")]

        [SerializeField]
        [Tooltip("Resource cost required to play this card.")]
        private int cost;

        #endregion


        #region Behavior

        [Header("Behavior")]

        [SerializeField]
        [Tooltip("Defines how the card behaves when executed (effects, sequences, logic).")]
        private CardExecutionDefinition execution;

        [SerializeField]
        [Tooltip("Set of tags used for synergy, filtering, and conditional effects.")]
        private CardTags tags;

        [SerializeField]
        [Tooltip("Determines how targets are selected (self, single enemy, directed, etc.).")]
        private CardTargeting targetingType;

        #endregion


        #region Public Properties

        /// <summary>
        /// Unique identifier of the card.
        /// Should remain stable between game versions
        /// to preserve save data and references.
        /// </summary>
        public string Id => id;

        /// <summary>
        /// Localized or display-ready title of the card.
        /// </summary>
        public string Title => title;

        /// <summary>
        /// Sprite used to visually represent the card.
        /// </summary>
        public Sprite Icon => icon;

        /// <summary>
        /// High-level card category.
        /// Used for filtering, UI grouping, and rule logic.
        /// </summary>
        public CardType Type => type;

        /// <summary>
        /// Energy cost required to play the card.
        /// </summary>
        public int Cost => cost;

        /// <summary>
        /// Detailed description of the card for UI explanation.
        /// </summary>
        public string Description => description;

        /// <summary>
        /// Defines the execution logic of the card.
        /// Encapsulates effect resolution behavior.
        /// </summary>
        public CardExecutionDefinition Execution => execution;

        /// <summary>
        /// Tags assigned to the card.
        /// Used for synergy systems, deck building rules,
        /// achievements, and conditional modifiers.
        /// </summary>
        public CardTags Tags => tags;

        /// <summary>
        /// Defines how the card selects or requires targets.
        /// </summary>
        public CardTargeting TargetingType => targetingType;

        #endregion
    }
}
