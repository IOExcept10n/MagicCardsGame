using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct EffectRemovedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public string EffectId { get; }
        public GameplayEventType Type => GameplayEventType.EffectRemoved;

        public EffectRemovedEvent(GameObject source, string effectId)
        {
            Source = source;
            EffectId = effectId;
        }
    }
}
