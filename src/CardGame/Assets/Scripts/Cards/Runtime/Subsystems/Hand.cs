using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Represents the player's hand of cards.
    /// </summary>
    public class Hand : CardCollection
    {
        /// <summary>
        /// Limit rules for this hand.
        /// </summary>
        public CardLimit Limit { get; } = new();

        /// <summary>
        /// Discards the specified card from hand to the provided discard pile.
        /// <br/>
        /// Publishes a <see cref="CardDiscardedEvent"/> on the owner.
        /// </summary>
        /// <param name="card">Card instance to discard.</param>
        /// <param name="discard">Discard pile to add the card to.</param>
        /// <param name="owner">Character who owns the hand.</param>
        public void Discard(CardInstance card, DiscardPile discard, Character owner)
        {
            if (!Remove(card))
                return;

            discard.Add(card);

            owner.Events.Publish(new CardDiscardedEvent(owner.gameObject, card));
        }

        /// <summary>
        /// Spawns a card into the hand.
        /// <br/>
        /// If adding the card would exceed the hard hand limit, it is instead spawned into the discard pile.
        /// </summary>
        /// <param name="card">Card instance to spawn.</param>
        /// <param name="cardSystem">Card system controlling this hand.</param>
        /// <param name="owner">Character who owns the hand.</param>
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
