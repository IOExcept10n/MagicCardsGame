using System;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class Hand : CardCollection
    {
        public CardLimit Limit { get; } = new();

        public event Action HandChanged;

        public void Discard(CardInstance card, DiscardPile discard, Character owner)
        {
            if (!Remove(card))
                return;

            discard.Add(card);

            owner.Events.Publish(new CardDiscardedEvent(owner.gameObject, card));
        }

        public override void SpawnCard(CardInstance card, CardSystem cardSystem, Character owner)
        {
            if (Limit.ExceedsHardLimit(Count))
            {
                cardSystem.DiscardPile.SpawnCard(card, cardSystem, owner);
                return;
            }
            base.SpawnCard(card, cardSystem, owner);
        }
    }
}