using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    public abstract class EffectBase<T> : EffectPrototype<T>, IEffectInstance where T : EffectBase<T>, new()
    {
        public EffectDefinition Definition { get; private set; }

        public bool IsFinished { get; private set; }
        protected float Level { get; private set; }
        protected Character Target { get; private set; }
        protected Character Source { get; private set; }
        protected float RemainingDuration { get; set; }

        public virtual void Initialize(EffectDefinition definition, EffectContext ctx)
        {
            Definition = definition;
            Target = ctx.Target;
            Source = ctx.Source;
            Level = ctx.Level;
            RemainingDuration = Definition.Duration;
        }

        public virtual void Interrupt()
        {
            IsFinished = true;
        }

        public virtual void OnApply()
        {
        }

        public virtual void OnRemove()
        {
        }

        public virtual void Refresh(EffectContext ctx)
        {
            RemainingDuration = Definition.Duration;
            Target = ctx.Target;
            Source = ctx.Source;
            Level = ctx.Level;
        }

        public virtual void Tick(float deltaTime)
        {
            RemainingDuration -= deltaTime;
            if (RemainingDuration <= 0)
                IsFinished = true;
        }
    }
}
