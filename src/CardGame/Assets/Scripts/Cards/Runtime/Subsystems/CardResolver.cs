using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Handles the execution and resolution of a card play.
    /// </summary>
    public class CardResolver
    {
        /// <summary>
        /// Attempts to execute a card play.
        /// <br/><br/>
        /// Flow:
        /// <list type="bullet">
        /// <item><description>Check blocking rules; return <see langword="false"/> if blocked</description></item>
        /// <item><description>Calculate cost; attempt to spend mana; return <see langword="false"/> if insufficient</description></item>
        /// <item><description>Remove card from hand; restore mana and return <see langword="false"/> if removal fails</description></item>
        /// <item><description>Add card to discard pile</description></item>
        /// <item><description>Execute the card's defined logic; restore mana if an exception occurs</description></item>
        /// <item><description>Publish <see cref="CardPlayedEvent"/></description></item>
        /// </list>
        /// </summary>
        /// <param name="ctx">Execution context containing all relevant runtime data.</param>
        /// <returns><see langword="true"/> if the card was successfully played; otherwise <see langword="false"/>.</returns>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Any exceptions during execution restore mana and propagate the exception.</description></item>
        /// <item><description>Card is always added to discard pile if removed from hand, even if execution fails.</description></item>
        /// </list>
        /// </remarks>
        public bool Execute(CardExecutionContext ctx)
        {
            if (!ctx.BlockSystem.CanPlay(ctx))
                return false;

            if (!ctx.Card.Definition.Execution.CanExecute(ctx))
                return false;

            int cost = ctx.CostSystem.GetCost(ctx);

            if (!ctx.ManaSystem.TrySpend(cost))
                return false;

            if (!ctx.Hand.Remove(ctx.Card))
            {
                ctx.ManaSystem.Restore(cost);
                return false;
            }

            if (!ctx.Card.IsOneTimeUse)
            {
                ctx.DiscardPile.Add(ctx.Card);
            }

            try
            {
                ctx.Card.Definition.Execution.Execute(ctx);
            }
            catch
            {
                ctx.ManaSystem.Restore(cost);
                throw;
            }

            ctx.Source.Events.Publish(new CardPlayedEvent(ctx.Source.gameObject, ctx.Card));

            return true;
        }

        /// <summary>
        /// Checks if the card can be executed.
        /// </summary>
        /// <param name="ctx">Context to check card execution with.</param>
        /// <returns><see langword="true"/> if the card can be executed with the specified context; otherwise <see langword="false"/>.</returns>
        public bool CanExecute(CardExecutionContext ctx) => CanAfford(ctx) && ctx.Card.Definition.Execution.CanExecute(ctx);

        /// <summary>
        /// Checks if the card can be hypothetically played, without noting target-specific card execution checks.
        /// </summary>
        /// <param name="ctx"></param>
        /// <returns></returns>
        public bool CanAfford(CardExecutionContext ctx) => ctx.BlockSystem.CanPlay(ctx) && ctx.ManaSystem.Current >= ctx.CostSystem.GetCost(ctx) && ctx.Hand.Contains(ctx.Card);
    }
}