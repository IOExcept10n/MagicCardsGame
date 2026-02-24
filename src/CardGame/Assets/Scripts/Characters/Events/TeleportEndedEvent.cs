using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct TeleportEndedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public Vector2 Position { get; }

        public GameplayEventType Type => GameplayEventType.TeleportEnded;

        public TeleportEndedEvent(GameObject source, Vector2 position)
        {
            Source = source;
            Position = position;
        }
    }
}
