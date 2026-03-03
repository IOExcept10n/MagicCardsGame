using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    /// <summary>
    /// Defines a type of the card execution that discards cards by specific filter.
    /// </summary>
    [CreateAssetMenu(menuName = "Cards/Executors/Discard Cards")]
    public class DiscardCardsDefinition : CardExecutionDefinition
    {
        [SerializeField] private int amount;
        [SerializeField] private CardType typeFilter;
        [SerializeField] private CardTags tagFilter;
        [SerializeField] private string idFilter;

        public override void Execute(CardExecutionContext ctx)
        {
            var filteredHand = ctx.Hand.Where(AppliedToFilter).ToList();

            for (int i = 0; i < amount; i++)
            {
                var card = filteredHand.Pop(ctx.Rng.Next(0, filteredHand.Count));
                if (card == null)
                    break;

                ctx.DiscardPile.Add(card);

                ctx.Source.Events.Publish(new CardDiscardedEvent(ctx.Source.gameObject, card));
            }
        }

        private bool AppliedToFilter(Runtime.CardInstance x) => 
            (typeFilter == CardType.None || x.Definition.Type == typeFilter) &&
            (tagFilter == CardTags.None || (x.Definition.Tags & tagFilter) == tagFilter) &&
            (string.IsNullOrWhiteSpace(idFilter) || (x.Definition.Id == idFilter));
    }
}