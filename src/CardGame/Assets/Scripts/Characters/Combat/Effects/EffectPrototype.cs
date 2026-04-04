using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    [Serializable]
    public abstract class EffectPrototype
    {
        public abstract IEffectInstance CreateEffect();
    }

    public abstract class EffectPrototype<TEffect> : EffectPrototype where TEffect : IEffectInstance, new()
    {
        public sealed override IEffectInstance CreateEffect() => new TEffect();
    }
}