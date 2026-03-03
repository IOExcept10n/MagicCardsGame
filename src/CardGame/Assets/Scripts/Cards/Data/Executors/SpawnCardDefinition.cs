using System;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    /// <summary>
    /// Defines a type of the card execution that spawns a specific new card in specific card zone.
    /// </summary>
    [CreateAssetMenu(menuName = "Cards/Executors/Spawn Card")]
    public class SpawnCardDefinition : CardExecutionDefinition
    {
        [SerializeField] private CardDefinition card;
        [SerializeField] private CardZone cardSpawnZone;

        public override void Execute(CardExecutionContext ctx)
        {
            ICardCollection zone = cardSpawnZone switch
            {
                CardZone.Deck => ctx.CardSystem.Deck,
                CardZone.Hand => ctx.CardSystem.Hand,
                CardZone.Discard => ctx.CardSystem.DiscardPile,
                _ => throw new InvalidOperationException()
            };

            zone.SpawnCard(new(card), ctx.CardSystem, ctx.Source);
        }
    }

    public enum CardZone
    {
        Discard,
        Hand,
        Deck
    }
}
