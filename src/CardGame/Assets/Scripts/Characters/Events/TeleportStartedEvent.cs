using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct TeleportStartedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public Vector2 From { get; }
        public Vector2 To { get; }

        public GameplayEventType Type => GameplayEventType.TeleportStarted;

        public TeleportStartedEvent(GameObject source, Vector2 from, Vector2 to)
        {
            Source = source;
            From = from;
            To = to;
        }
    }
}
