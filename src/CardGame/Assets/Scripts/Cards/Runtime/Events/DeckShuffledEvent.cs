using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events
{
    /// <summary>
    /// Event fired when the deck is shuffled.
    /// </summary>
    public readonly struct DeckShuffledEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public GameplayEventType Type => GameplayEventType.DeckShuffled;

        public DeckShuffledEvent(GameObject source)
        {
            Source = source;
        }
    }
}
