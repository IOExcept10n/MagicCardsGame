using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class CardResolver
    {
        public bool Execute(CardExecutionContext ctx)
        {
            if (!ctx.BlockSystem.CanPlay(ctx))
                return false;

            int cost = ctx.CostSystem.GetCost(ctx);

            if (!ctx.ManaSystem.TrySpend(cost))
                return false;

            if (!ctx.Hand.Remove(ctx.Card))
            {
                ctx.ManaSystem.Restore(cost);
                return false;
            }

            ctx.DiscardPile.Add(ctx.Card);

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
    }
}