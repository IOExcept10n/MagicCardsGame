using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    [CreateAssetMenu(menuName = "Cards/Executors/Shadow Clone Card Definition")]
    class ShadowCloneCardDefinition : CardExecutionDefinition
    {
        public override void Execute(CardExecutionContext ctx)
        {
            if (ctx.CardSystem.Deck.Cards.Count > 0)
            {
                var cardToClone = ctx.CardSystem.Deck.Cards[^1];

                var clone = new CardInstance(cardToClone.Definition)
                {
                    IsOneTimeUse = true,
                    RuntimeCost = cardToClone.RuntimeCost,
                    IsBlocked = cardToClone.IsBlocked
                };

                ctx.CardSystem.Hand.SpawnCard(clone, ctx.CardSystem, ctx.Source);

            }
        }
    }
}
