namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Interface for a cost modifier that can adjust the runtime cost of a card.
    /// </summary>
    public interface ICardCostModifier
    {
        /// <summary>
        /// Calculates a modified cost for a card based on its execution context.
        /// </summary>
        /// <param name="ctx">The execution context of the card being played.</param>
        /// <param name="currentCost">The current cost before this modifier is applied.</param>
        /// <returns>The modified cost after applying this rule.</returns>
        /// <remarks>
        /// Multiple modifiers can be applied sequentially by <see cref="CardCostSystem"/>.
        /// The result is typically clamped to a minimum of zero by the cost system.
        /// </remarks>
        int Modify(CardExecutionContext ctx, int currentCost);
    }
}
