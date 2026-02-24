using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events
{
    public readonly struct CardDiscardedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public CardInstance Card { get; }

        public GameplayEventType Type => GameplayEventType.CardDiscarded;

        public CardDiscardedEvent(GameObject source, CardInstance card)
        {
            Source = source;
            Card = card;
        }
    }
}
