using System;
using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class CardCostSystem
    {
        private readonly List<ICardCostModifier> modifiers = new();

        public void Add(ICardCostModifier modifier)
            => modifiers.Add(modifier);

        public void Remove(ICardCostModifier modifier)
            => modifiers.Remove(modifier);

        public int GetCost(CardExecutionContext ctx)
        {
            int cost = ctx.Card.Definition.Cost;

            foreach (var modifier in modifiers)
                cost = modifier.Modify(ctx, cost);

            return Math.Max(0, cost);
        }
    }
}