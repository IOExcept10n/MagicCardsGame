using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct EffectAppliedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public string EffectId { get; }
        public GameObject Applier { get; }

        public GameplayEventType Type => GameplayEventType.EffectApplied;

        public EffectAppliedEvent(GameObject source, string effectId, GameObject applier)
        {
            Source = source;
            EffectId = effectId;
            Applier = applier;
        }
    }
}
