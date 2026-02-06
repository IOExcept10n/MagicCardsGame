using MIDIFrogs.CardGame.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Events
{
    public readonly struct DeathEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public GameObject Killer { get; }

        public GameplayEventType Type => GameplayEventType.Death;

        public DeathEvent(GameObject source, GameObject killer)
        {
            Source = source;
            Killer = killer;
        }
    }
}
