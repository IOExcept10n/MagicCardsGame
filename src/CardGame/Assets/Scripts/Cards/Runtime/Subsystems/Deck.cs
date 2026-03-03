using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Represents the player's draw deck.
    /// </summary>
    public class Deck : CardCollection
    {
        /// <summary>
        /// Draws a card from the deck.
        /// <br/>
        /// If the deck is empty, it refills from discard and reshuffles.
        /// </summary>
        /// <param name="discard">Discard pile to use for refill.</param>
        /// <param name="rng">Deterministic RNG for shuffling.</param>
        /// <param name="character">Owning character for event publishing.</param>
        /// <returns>The drawn <see cref="CardInstance"/> or null if deck and discard are empty.</returns>
        public CardInstance Draw(DiscardPile discard, DeterministicRng rng, Character character)
        {
            if (Items.Count == 0)
            {
                if (discard.Count == 0)
                    return null;
                RefillAndReshuffle(discard, rng, character);
            }

            return DrawInternal();
        }

        /// <summary>
        /// Refills deck from discard pile and shuffles it.
        /// </summary>
        private void RefillAndReshuffle(DiscardPile discard, DeterministicRng rng, Character character)
        {
            RefillFromDiscard(discard, character);
            Shuffle(rng, character);
        }

        /// <summary>
        /// Internal draw operation without refilling.
        /// <br/>
        /// Returns null if deck is empty. 
        /// </summary>
        private CardInstance DrawInternal()
        {
            if (Items.Count == 0)
                return null;

            return this.Pop();
        }

        /// <summary>
        /// Shuffles the deck using the provided deterministic RNG.
        /// <br/>
        /// Publishes a <see cref="DeckShuffledEvent"/> after shuffling.
        /// </summary>
        /// <param name="random">RNG to use for shuffling.</param>
        /// <param name="character">Character for event publishing.</param>
        public void Shuffle(DeterministicRng random, Character character)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                int j = random.Next(i, Items.Count);
                (Items[i], Items[j]) = (Items[j], Items[i]);
            }
            character.Events.Publish<DeckShuffledEvent>(new(character.gameObject));
        }

        /// <summary>
        /// Moves all cards from the discard pile into the deck.
        /// <br/>
        /// Clears the discard pile and publishes <see cref="DeckRefilledFromDiscardEvent"/>.
        /// </summary>
        /// <param name="discard">Discard pile to refill from.</param>
        /// <param name="character">Character for event publishing.</param>
        public void RefillFromDiscard(DiscardPile discard, Character character)
        {
            discard.Cards.ForEach(Add);
            discard.Clear();
            character.Events.Publish<DeckRefilledFromDiscardEvent>(new(character.gameObject));
        }
    }
}