using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events
{
    /// <summary>
    /// Event fired when a card is destroyed or removed from the game.
    /// </summary>
    public readonly struct CardDestroyedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public CardInstance Card { get; }
        public GameplayEventType Type => GameplayEventType.CardDestroyed;

        public CardDestroyedEvent(GameObject source, CardInstance card)
        {
            Source = source;
            Card = card;
        }
    }
}
