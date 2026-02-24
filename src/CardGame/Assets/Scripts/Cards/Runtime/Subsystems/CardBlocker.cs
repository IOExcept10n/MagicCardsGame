using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class CardBlocker
    {
        private readonly List<ICardBlockRule> rules = new();

        public bool IsGloballyBlocked { get; set; }

        public void Add(ICardBlockRule rule)
            => rules.Add(rule);

        public void Remove(ICardBlockRule rule)
            => rules.Remove(rule);

        public bool CanPlay(CardExecutionContext ctx)
        {
            if (IsGloballyBlocked || ctx.SkillSystem.IsBlocked)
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
