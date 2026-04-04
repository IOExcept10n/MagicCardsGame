namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    public abstract class InstantEffectBase<T> : EffectBase<T> where T : EffectBase<T>, new()
    {
        public sealed override void Refresh(EffectContext ctx) => base.Refresh(ctx);

        public sealed override void Tick(float deltaTime) => base.Tick(deltaTime);

        public sealed override void Initialize(EffectDefinition definition, EffectContext ctx)
        {
            base.Initialize(definition, ctx);
            Execute(ctx);
        }

        public sealed override void OnApply() => base.OnApply();

        public sealed override void OnRemove() => base.OnRemove();

        public sealed override void Interrupt() => base.Interrupt();

        protected abstract void Execute(EffectContext ctx);
    }
}
