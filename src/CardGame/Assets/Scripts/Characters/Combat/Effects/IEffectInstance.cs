namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    public interface IReadOnlyEffectInstance
    {
        EffectDefinition Definition { get; }
        bool IsFinished { get; }
        int Level { get; }
    }

    public interface IEffectInstance : IReadOnlyEffectInstance
    {
        void Initialize(EffectDefinition definition, EffectContext ctx);

        void OnApply();

        void OnRemove();

        void Interrupt();

        void Refresh(EffectContext ctx);

        void Tick(float deltaTime);
    }
}
