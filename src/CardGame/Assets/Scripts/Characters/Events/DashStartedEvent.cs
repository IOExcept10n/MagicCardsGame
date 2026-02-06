using MIDIFrogs.CardGame.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Events
{
    public readonly struct DashStartedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public Vector2 Direction { get; }

        public GameplayEventType Type => GameplayEventType.DashStarted;

        public DashStartedEvent(GameObject source, Vector2 direction)
        {
            Source = source;
            Direction = direction;
        }
    }
}
