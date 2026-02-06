using MIDIFrogs.CardGame.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Events
{
    public readonly struct JumpStartedEvent : IGameplayEvent
    {
        public GameObject Source { get; }

        public GameplayEventType Type => GameplayEventType.JumpStarted;

        public JumpStartedEvent(GameObject source)
        {
            Source = source;
        }
    }
}
