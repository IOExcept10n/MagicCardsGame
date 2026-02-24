using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class Deck : CardCollection
    {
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

        private void RefillAndReshuffle(DiscardPile discard, DeterministicRng rng, Character character)
        {
            RefillFromDiscard(discard, character);
            Shuffle(rng, character);
        }

        private CardInstance DrawInternal()
        {
            if (Items.Count == 0)
                return null;

            var last = Items[^1];
            Items.RemoveAt(Items.Count - 1);
            return last;
        }

        public void Shuffle(DeterministicRng random, Character character)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                int j = random.Next(i, Items.Count);
                (Items[i], Items[j]) = (Items[j], Items[i]);
            }
            character.Events.Publish<DeckShuffledEvent>(new(character.gameObject));
        }

        public void RefillFromDiscard(DiscardPile discard, Character character)
        {
            discard.Cards.ForEach(Add);
            discard.Clear();
            character.Events.Publish<DeckRefillecFromDiscardEvent>(new(character.gameObject));
        }
    }
}