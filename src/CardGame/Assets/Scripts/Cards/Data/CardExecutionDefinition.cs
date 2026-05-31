using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    /// <summary>
    /// Base class for defining card execution behavior.
    /// 
    /// Each concrete implementation encapsulates
    /// the logic performed when the card is resolved.
    /// </summary>
    /// <remarks>
    /// This class should contain only configuration data.
    /// Runtime state must be stored inside CardExecutionContext
    /// or other runtime systems.
    /// </remarks>
    public abstract class CardExecutionDefinition : ScriptableObject
    {
        /// <summary>
        /// Checks if the card can be played.
        /// </summary>
        /// <param name="ctx">Context to execute the card.</param>
        /// <returns><see langword="true"/> if the card can be played at the moment with specified context; otherwise <see langword="false"/>.</returns>
        public virtual bool CanExecute(CardExecutionContext ctx) => true;

        /// <summary>
        /// Executes the card's behavior using the provided context.
        /// 
        /// The context contains runtime information such as:
        /// <list type="bullet">
        /// <item>Source entity</item>
        /// <item>Targets</item>
        /// <item>Played card context</item>
        /// <item>Game systems access</item>
        /// </list>
        /// </summary>
        /// <param name="ctx">
        /// Runtime execution context containing all data
        /// required to resolve the card.
        /// </param>
        public abstract void Execute(CardExecutionContext ctx);
    }
}
