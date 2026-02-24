using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct HealedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public GameObject Healer { get; }
        public int Amount { get; }

        public GameplayEventType Type => GameplayEventType.Healed;

        public HealedEvent(GameObject source, GameObject healer, int amount)
        {
            Source = source;
            Healer = healer;
            Amount = amount;
        }
    }
}
