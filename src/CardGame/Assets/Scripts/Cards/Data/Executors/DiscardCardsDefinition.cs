using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    [CreateAssetMenu(menuName = "Cards/Executors/Discard Cards")]
    public class DiscardCardsDefinition : CardExecutionDefinition
    {
        [SerializeField] private int amount;

        public override void Execute(CardExecutionContext ctx)
        {
            for (int i = 0; i < amount; i++)
            {
                var card = ctx.Hand.Pop(ctx.Rng.Next(0, ctx.Hand.Count));
                if (card == null)
                    break;

                ctx.DiscardPile.Add(card);

                ctx.Source.Events.Publish(new CardDiscardedEvent(ctx.Source.gameObject, card));
            }
        }
    }
}