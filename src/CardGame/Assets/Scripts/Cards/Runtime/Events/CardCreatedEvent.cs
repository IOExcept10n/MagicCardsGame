using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events
{
    /// <summary>
    /// Event fired when a card is created (spawned into a collection).
    /// </summary>
    public readonly struct CardCreatedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public CardInstance Card { get; }
        public GameplayEventType Type => GameplayEventType.CardCreated;

        public CardCreatedEvent(GameObject source, CardInstance card)
        {
            Source = source;
            Card = card;
        }
    }
}
