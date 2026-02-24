using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct LandedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public float ImpactVelocity { get; }

        public GameplayEventType Type => GameplayEventType.Landed;

        public LandedEvent(GameObject source, float impactVelocity)
        {
            Source = source;
            ImpactVelocity = impactVelocity;
        }
    }
}
