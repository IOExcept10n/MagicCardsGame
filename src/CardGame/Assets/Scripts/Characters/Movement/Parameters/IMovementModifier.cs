namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters
{
    public interface IMovementModifier<T> : IMovementModifier where T : struct, IMovementStats
    {
        void Apply(ref T parameters);
    }

    public interface IMovementModifier : IModifier
    {
    }

    public interface IMovementStats
    {
    }
}
