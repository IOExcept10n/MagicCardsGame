using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct ManaSpentEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public int Amount { get; }

        public GameplayEventType Type => GameplayEventType.ManaSpent;

        public ManaSpentEvent(GameObject source, int amount)
        {
            Source = source;
            Amount = amount;
        }
    }
}
