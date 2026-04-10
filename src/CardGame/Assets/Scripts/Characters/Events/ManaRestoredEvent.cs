using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct ManaRestoredEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public int Amount { get; }

        public GameplayEventType Type => GameplayEventType.ManaSpent;

        public ManaRestoredEvent(GameObject source, int amount)
        {
            Source = source;
            Amount = amount;
        }
    }
}
