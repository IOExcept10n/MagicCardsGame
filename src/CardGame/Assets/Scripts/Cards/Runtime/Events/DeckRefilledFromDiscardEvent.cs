using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events
{
    /// <summary>
    /// Event fired when the deck is refilled from the discard pile.
    /// </summary>
    public readonly struct DeckRefilledFromDiscardEvent : IGameplayEvent
    {
        public GameObject Source { get; }

        public GameplayEventType Type => GameplayEventType.DeckShuffled;

        public DeckRefilledFromDiscardEvent(GameObject source)
        {
            Source = source;
        }
    }
}
