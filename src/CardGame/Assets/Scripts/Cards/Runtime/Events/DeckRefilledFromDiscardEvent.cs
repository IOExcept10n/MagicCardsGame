using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events
{
    public readonly struct DeckRefillecFromDiscardEvent : IGameplayEvent
    {
        public GameObject Source { get; }

        public GameplayEventType Type => GameplayEventType.DeckShuffled;

        public DeckRefillecFromDiscardEvent(GameObject source)
        {
            Source = source;
        }
    }
}
