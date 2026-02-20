using MIDIFrogs.CardGame.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Cards.Runtime
{
    public class CardSystem : CharacterComponent
    {
        public Deck Deck { get; }
        public Hand Hand { get; }
        public DiscardPile DiscardPile { get; }
        public ManaSystem ManaSystem { get; }
        public CardBlocker Blocker { get; }
        public CardCostModifier CostModifier { get; }
        //public CardResolver Resolver { get; }
    }
}
