using System;
using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Responsible for calculating the final runtime cost of a card.
    /// </summary>
    public class CardCostSystem
    {
        private readonly List<ICardCostModifier> modifiers = new();

        /// <summary>
        /// Registers a new cost modifier.
        /// <br/>
        /// Modifiers are applied in insertion order.
        /// </summary>
        /// <param name="modifier">Modifier to add.</param>
        public void Add(ICardCostModifier modifier)
            => modifiers.Add(modifier);

        /// <summary>
        /// Removes a previously registered cost modifier.
        /// </summary>
        /// <param name="modifier">Modifier to remove.</param>
        public void Remove(ICardCostModifier modifier)
            => modifiers.Remove(modifier);

        /// <summary>
        /// Calculates the final cost of a card in the given execution context.
        /// </summary>
        /// <param name="ctx">Execution context used for modifier evaluation.</param>
        /// <returns>Final computed card cost (never negative).</returns>
        /// <remarks>
        /// Modifier order affects the final result.
        /// <br/>
        /// The system guarantees that returned cost is never below zero.
        /// <br/>
        /// This method does not mutate card state.
        /// </remarks>
        public int GetCost(CardExecutionContext ctx)
        {
            int cost = ctx.Card.Definition.Cost;

            foreach (var modifier in modifiers)
                cost = modifier.Modify(ctx, cost);

            return Math.Max(0, cost);
        }
    }
}
