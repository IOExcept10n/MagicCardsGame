using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events
{
    public readonly struct CardPlayedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public CardInstance Card { get; }

        public GameplayEventType Type => GameplayEventType.CardPlayed;

        public CardPlayedEvent(GameObject source, CardInstance card)
        {
            Source = source;
            Card = card;
        }
    }
}
