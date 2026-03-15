using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Responsible for determining whether a card can be played.
    /// <br/><br/>
    /// Blocking is evaluated using:
    /// <list type="bullet">
    /// <item><description>Global blocking flag</description></item>
    /// <item><description>Skill system blocking state</description></item>
    /// <item><description>Per-card blocking state</description></item>
    /// <item><description>Registered custom block rules</description></item>
    /// </list>
    /// </summary>
    public class CardBlocker
    {
        private readonly List<ICardBlockRule> rules = new();

        /// <summary>
        /// When true, all cards are prevented from being played.
        /// </summary>
        public bool IsGloballyBlocked { get; set; }

        /// <summary>
        /// Registers a new blocking rule.
        /// <br/>
        /// Rules are evaluated in insertion order.
        /// </summary>
        /// <param name="rule">Rule to add.</param>
        public void Add(ICardBlockRule rule)
            => rules.Add(rule);

        /// <summary>
        /// Removes a previously registered blocking rule.
        /// </summary>
        /// <param name="rule">Rule to remove.</param>
        public void Remove(ICardBlockRule rule)
            => rules.Remove(rule);

        /// <summary>
        /// Evaluates whether the specified card execution context
        /// is allowed to proceed.
        /// </summary>
        /// <param name="ctx">Execution context describing the attempted play.</param>
        /// <returns>
        /// True if the card can be played; otherwise false.
        /// </returns>
        /// <remarks>
        /// Evaluation stops immediately on the first failing condition.
        /// <br/>
        /// This method performs no side effects and does not modify state.
        /// </remarks>
        public bool CanPlay(CardExecutionContext ctx)
        {
            if (IsGloballyBlocked || !ctx.ControlLock.IsSkillAllowed)
                return false;

            if (ctx.Card.IsBlocked)
                return false;

            foreach (var rule in rules)
            {
                if (!rule.CanPlay(ctx))
                    return false;
            }

            return true;
        }
    }
}
